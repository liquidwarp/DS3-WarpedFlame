using System.Text;
using WarpedSoft;

internal static class Game
{
    // DARK SOULS III Data1 public key from Smithbox / Andre.Formats.
    private const string PublicKey = """
        -----BEGIN RSA PUBLIC KEY-----
        MIIBCwKCAQEA05hqyboW/qZaJ3GBIABFVt1X1aa0/sKINklvpkTRC+5Ytbxvp18L
        M1gN6gjTgSJiPUgdlaMbptVa66MzvilEk60aHyVVEhtFWy+HzUZ3xRQm6r/2qsK3
        8wXndgEU5JIT2jrBXZcZfYDCkUkjsGVkYqjBNKfp+c5jlnNwbieUihWTSEO+DA8n
        aaCCzZD3e7rKhDQyLCkpdsGmuqBvl02Ou7QeehbPPno78mOYs2XkP6NGqbFFGQwa
        swyyyXlQ23N15ZaFGRRR0xYjrX4LSe6OJ8Mx/Zkec0o7L28CgwCTmcD2wO8TEATE
        AUbbV+1Su9uq2+wQxgnsAp+xzhn9og9hmwIEC35bSQ==
        -----END RSA PUBLIC KEY-----
        """;

    public static readonly Regulation Regulation = new(
        fileName: "Data0.bdt",
        version: "01350000",
        vanillaDigest: "7D76E1AA3CCBA1FF057BBA4A16FCEC7B88A543EB7787ADE7CC5F9FC3C6FD5BAB",
        key: Encoding.ASCII.GetBytes("ds3#jn/8_7(rsY9pg55GFN7VFL#+3n/)"),
        codec: Dcx.Deflate);

    public static readonly ModBuilder Builder = new(Regulation, new Graphics(
        archive: new Archive("Data1", PublicKey,
            "2443FDB7A2CA08842C3B118E0260DAEDA4566A566759068CF44E2E9C5AB253DD",
            ArchiveLayout.Hash32),
        expected: new Coverage(193, 114, 101, 172),
        effects: new EffectFields(["Yebis-Enable Choromaticaberration", "Yebis-Chromatic Aberration Enable"],
            [3], "Yebis-Vignette Power")));
}
