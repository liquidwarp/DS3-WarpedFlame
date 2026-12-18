using WarpedSoft;
using System.Security.Cryptography;
using static System.BitConverter;

internal sealed class Verify(byte[] stock, byte[] mod, IReadOnlyDictionary<(string Table, string Name), Field> fields)
{
    private const int FlaskTiers = 11;
    private const int FirstNpcPreset = 4000;
    private readonly Dictionary<string, Binder.Table> before = Binder.Index(stock);
    private readonly Dictionary<string, Binder.Table> after = Binder.Index(mod);

    public static void Build(BuildResult result)
    {
        var (_, mod) = Game.Regulation.Read(Path.Combine(result.Output, Game.Regulation.FileName), requireVanilla: false);
        var verify = new Verify(result.Stock, mod, result.Patch.Fields);
        verify.CheckTables();
        verify.CheckCamera();
        verify.CheckBosses();
        verify.CheckFlasks();
        verify.CheckAccessory();
        verify.CheckPackage(result.Output, result.Graphics ?? throw new InvalidDataException("Missing graphics."));
        Console.WriteLine("Regression tests passed.");
    }

    private static void Check(bool condition, string problem)
    {
        if (!condition) throw new InvalidDataException($"Test failed: {problem}");
    }

    private decimal Value(string table, RowKey row, string field, bool vanilla = false)
    {
        var source = vanilla ? before : after;
        return fields[(table, field)].Read(vanilla ? stock : mod, source[table].Offset(row));
    }

    private void CheckTables()
    {
        Check(before.Count == 103 && before.Count == after.Count, "binder entry count");
        foreach (var (name, original) in before)
        {
            var patched = after[name];
            int additions = name == "EquipParamGoods" ? 2 * FlaskTiers : 0;
            Check(patched.Count == original.Count + additions, name + " row count");
            Check(original.Rows.Keys.All(patched.Rows.ContainsKey), name + " missing row");
            if (name is "NpcThinkParam" or "Magic" or "SwordArtsParam" || original.Count == 0)
                Check(stock.AsSpan(original.Start, original.Size).SequenceEqual(mod.AsSpan(patched.Start, patched.Size)),
                    name + " must remain byte-identical");
        }
    }

    private void CheckCamera()
    {
        const int fovOffset = 20;
        var cam = before["LockCamParam"];
        var expected = stock.AsSpan(cam.Start, cam.Size).ToArray();
        TryWriteBytes(expected.AsSpan(cam.Offset(new RowKey(0)) - cam.Start + fovOffset), 55f);
        Check(expected.AsSpan().SequenceEqual(mod.AsSpan(after["LockCamParam"].Start, cam.Size)), "FoV only");
    }

    private void CheckBosses()
    {
        int hpChanges = 0;
        foreach (var row in before["NpcParam"].Rows.Keys)
        {
            decimal original = Value("NpcParam", row, "hp", vanilla: true);
            decimal actual = Value("NpcParam", row, "hp");
            if (original == actual) continue;
            Check(row.Occurrence == 1 && actual == decimal.Round(original * 0.33m), $"boss HP {row}");
            hpChanges++;
        }
        Check(hpChanges == 32, "boss row count");

        int[] phases =
        [
            501000, 503000, 502001, 502002, 525000, 525001, 525100,
            601001, 602000, 602001, 620000, 620100
        ];
        foreach (int id in phases)
        {
            var row = new RowKey(id);
            decimal hp = Value("NpcParam", row, "hp", vanilla: true);
            Check(Value("NpcParam", row, "hp") == decimal.Round(hp * 0.33m), $"phase {id}");
        }
        foreach (int id in new[] { 221300, 221800 })
        {
            var row = new RowKey(id);
            decimal rate = Value("SpEffectParam", row, "maxHpRate", vanilla: true);
            Check(Value("SpEffectParam", row, "maxHpRate") == rate * 0.33m, $"humanoid boss effect {id}");
        }
    }

    private void CheckFlasks()
    {
        var goods = before["EquipParamGoods"];
        var modified = after["EquipParamGoods"];
        var copies = new Dictionary<int, int>();
        foreach (var (first, firstCopy) in new[] { (151, 98000), (191, 98100) })
        {
            for (int tier = 0; tier < FlaskTiers; tier++)
            {
                int id = first + 2 * tier;
                var source = new RowKey(id);
                var copy = new RowKey(firstCopy + tier);
                copies.Add(id, copy.Id);

                var expected = stock.AsSpan(goods.Offset(source), goods.Width).ToArray();
                Check(expected.AsSpan().SequenceEqual(mod.AsSpan(modified.Offset(copy), goods.Width)),
                    $"NPC flask copy {id}");
                // Only the isConsume bit may change on charged player flasks.
                Check((expected[68] & 0x80) != 0, $"stock flask consumption {id}");
                expected[68] &= 0x7f;
                Check(expected.AsSpan().SequenceEqual(mod.AsSpan(modified.Offset(source), goods.Width)),
                    $"reusable player flask {id}");

                var empty = new RowKey(id - 1);
                Check(stock.AsSpan(goods.Offset(empty), goods.Width).SequenceEqual(
                    mod.AsSpan(modified.Offset(empty), goods.Width)), $"empty flask {id - 1}");
            }
        }
        CheckFlaskReferences(copies);
    }

    private void CheckFlaskReferences(Dictionary<int, int> copies)
    {
        // Check all ten primary and eight secondary slots independently of the layout CSV.
        var presets = before["CharaInitParam"];
        var modified = after["CharaInitParam"];
        int redirected = 0, retained = 0;
        foreach (var row in presets.Rows.Keys)
        {
            var expected = stock.AsSpan(presets.Offset(row), presets.Width).ToArray();
            foreach (var (start, count) in new[] { (124, 10), (268, 8) })
            {
                for (int slot = 0; slot < count; slot++)
                {
                    int offset = start + slot * sizeof(int);
                    if (!copies.TryGetValue(ToInt32(expected, offset), out int copy)) continue;
                    if (row.Id >= FirstNpcPreset)
                    {
                        TryWriteBytes(expected.AsSpan(offset), copy);
                        redirected++;
                    }
                    else retained++;
                }
            }
            Check(expected.AsSpan().SequenceEqual(mod.AsSpan(modified.Offset(row), modified.Width)),
                $"flask references and preserved loadout {row}");
        }
        Check(redirected == 1647 && retained == 16, $"flask references: {redirected} redirected, {retained} retained");
    }

    private void CheckAccessory()
    {
        // Independent byte offsets ensure only recovery changes and the HP bonus survives.
        const int effectOffset = 0, recoveryOffset = 184;
        var effects = after["SpEffectParam"];
        foreach (var (item, effect) in new[] { (20000, 112000000), (20001, 112000100), (20002, 112000200), (20003, 112000300) })
        {
            int accessory = after["EquipParamAccessory"].Offset(new RowKey(item));
            Check(ToInt32(mod, accessory + effectOffset) == effect, $"accessory {item}");
            var key = new RowKey(effect);
            int original = before["SpEffectParam"].Offset(key);
            var row = stock.AsSpan(original, effects.Width).ToArray();
            Check(ToInt32(row, recoveryOffset) == 0, $"stock recovery {effect}");
            TryWriteBytes(row.AsSpan(recoveryOffset), 9);
            Check(row.AsSpan().SequenceEqual(mod.AsSpan(effects.Offset(key), effects.Width)),
                $"accessory recovery and preserved HP {effect}");
        }
    }

    private void CheckPackage(string output, Graphics.Result graphics)
    {
        Check(Value("Bullet", new RowKey(500), "initVellocity") == 37.5m, "arrow velocity");
        Check(Directory.GetFiles(output, "*", SearchOption.AllDirectories).Length == 115, "package file count");
        Check(Convert.ToHexString(SHA256.HashData(mod)) == "31203781A10DF1F555DD2ABDAC5F0214C8BBC1CD9E2FF70B53F8DC26DA4C857C",
            "decoded regulation digest");
        Check(graphics.Digest == "12A1EA7112DA9E922AC4AD900FFFAF78E2C652443EE06711D700E15ED7F03035", "decoded assets digest");
    }
}
