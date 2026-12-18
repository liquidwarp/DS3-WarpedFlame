using WarpedSoft;
using System.Security.Cryptography;
using static System.BitConverter;

internal sealed class Verify(byte[] stock, byte[] mod, IReadOnlyDictionary<(string Table, string Name), Field> fields)
{
    private const int FlaskTiers = 11;
    private const int FirstFlask = 151;
    private const int FirstCopy = 98000;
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
        verify.CheckFlaskReferences();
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
            int additions = name == "EquipParamGoods" ? FlaskTiers : 0;
            Check(patched.Count == original.Count + additions, name + " row count");
            Check(original.Rows.Keys.All(patched.Rows.ContainsKey), name + " missing row");
            if (name == "NpcThinkParam" || original.Count == 0)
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
        for (int tier = 0; tier < FlaskTiers; tier++)
        {
            int id = FirstFlask + 2 * tier;
            var source = new RowKey(id);
            var copy = new RowKey(FirstCopy + tier);
            Check(Value("EquipParamGoods", source, "isConsume") == 0, $"reusable healing {id}");
            Check(stock.AsSpan(goods.Offset(source), goods.Width).SequenceEqual(
                mod.AsSpan(modified.Offset(copy), goods.Width)), $"NPC flask copy {id}");
            foreach (int untouched in new[] { id - 1, id + 40 })
            {
                var row = new RowKey(untouched);
                Check(stock.AsSpan(goods.Offset(row), goods.Width).SequenceEqual(
                    mod.AsSpan(modified.Offset(row), goods.Width)), $"empty or FP flask {untouched}");
            }
        }
    }

    private void CheckFlaskReferences()
    {
        // Derive expected IDs independently of the patch CSV, including secondary item slots.
        const string table = "CharaInitParam";
        string[] slots = ["Item_01", "Item_05"];
        var copies = Enumerable.Range(0, FlaskTiers).ToDictionary(tier => FirstFlask + 2 * tier, tier => FirstCopy + tier);
        int redirected = 0, retained = 0;
        foreach (var row in before[table].Rows.Keys)
        {
            foreach (string slot in slots)
            {
                int expected = (int)Value(table, row, slot, vanilla: true);
                if (copies.TryGetValue(expected, out int copy))
                {
                    if (row.Id >= FirstNpcPreset)
                    {
                        expected = copy;
                        redirected++;
                    }
                    else retained++;
                }
                decimal actual = Value(table, row, slot);
                Check(actual == expected, $"preset {row} {slot} expected {expected}, found {actual}");
            }
        }
        Check(redirected == 1148 && retained == 16, $"flask references: {redirected} redirected, {retained} retained");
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
        Check(Value("Magic", new RowKey(1300000), "refIdFpCost1") == 5, "basic spell FP");
        Check(Value("Bullet", new RowKey(500), "initVellocity") == 37.5m, "arrow velocity");
        Check(Directory.GetFiles(output, "*", SearchOption.AllDirectories).Length == 115, "package file count");
        Check(Convert.ToHexString(SHA256.HashData(mod)) == "C37128B1A04CADA306EA8F7C022C23A18569FF30CED4E79E90F37F09ACB55661",
            "decoded regulation digest");
        Check(graphics.Digest == "12A1EA7112DA9E922AC4AD900FFFAF78E2C652443EE06711D700E15ED7F03035", "decoded assets digest");
    }
}
