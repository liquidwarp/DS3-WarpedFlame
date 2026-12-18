using System.Text;
using WarpedSoft;

internal static class Game
{
    // DARK SOULS III Data1 public key from Smithbox / Andre.Formats.
    private const string GraphicsKey = """
        -----BEGIN RSA PUBLIC KEY-----
        MIIBCwKCAQEA05hqyboW/qZaJ3GBIABFVt1X1aa0/sKINklvpkTRC+5Ytbxvp18L
        M1gN6gjTgSJiPUgdlaMbptVa66MzvilEk60aHyVVEhtFWy+HzUZ3xRQm6r/2qsK3
        8wXndgEU5JIT2jrBXZcZfYDCkUkjsGVkYqjBNKfp+c5jlnNwbieUihWTSEO+DA8n
        aaCCzZD3e7rKhDQyLCkpdsGmuqBvl02Ou7QeehbPPno78mOYs2XkP6NGqbFFGQwa
        swyyyXlQ23N15ZaFGRRR0xYjrX4LSe6OJ8Mx/Zkec0o7L28CgwCTmcD2wO8TEATE
        AUbbV+1Su9uq2+wQxgnsAp+xzhn9og9hmwIEC35bSQ==
        -----END RSA PUBLIC KEY-----
        """;

    // Data3 public key from Smithbox / Andre.Formats.
    private const string AnimationKey = """
        -----BEGIN RSA PUBLIC KEY-----
        MIIBCwKCAQEAqLytWD20TSXPeAA1RGDwPW18nJwe2rBX+0HPtdzFmQc/KmQlWrP+
        94k6KClK5f7m0xUHwT8+yFGLxPdRvUPyOhBEnRA6tkObVDSxij5y0Jh4h4ilAO73
        I8VMcmscS71UKkck4444+eR4vVd+SPlzIu8VgqLefvEn/sX/pAevDp7w+gD0NgvO
        e9U6iWEXKwTOPB97X+Y2uB03gSSognmV8h2dtUFJ4Ryn5jrpWmsuUbdvGp0CWBKH
        CFruNXnfsG0hlf9LqbVmEzbFl/MhjBmbVjjtelorZsoLPK+OiPTHW5EcwwnPh1vH
        FFGM7qRMc0yvHqJnniEWDsSz8Bvg+GxpgQIEC8XNVw==
        -----END RSA PUBLIC KEY-----
        """;

    public static readonly Regulation Regulation = new(
        fileName: "Data0.bdt",
        version: "01350000",
        vanillaDigest: "7D76E1AA3CCBA1FF057BBA4A16FCEC7B88A543EB7787ADE7CC5F9FC3C6FD5BAB",
        key: Encoding.ASCII.GetBytes("ds3#jn/8_7(rsY9pg55GFN7VFL#+3n/)"),
        codec: Dcx.Deflate);

    private static readonly Graphics DrawParams = new(
        archive: new Archive("Data1", GraphicsKey,
            "2443FDB7A2CA08842C3B118E0260DAEDA4566A566759068CF44E2E9C5AB253DD",
            ArchiveLayout.Hash32),
        expected: new Coverage(193, 114, 101, 172),
        effects: new EffectFields(["Yebis-Enable Choromaticaberration", "Yebis-Chromatic Aberration Enable"],
            [3], "Yebis-Vignette Power"));

    private static readonly DrinkMovement Drinking = new(
        archive: new Archive("Data3", AnimationKey,
            "FAEC0D3646C87204C6EBC9CAAD4913B7723C3B6E1E6D17781811EC4F47AAB2E7",
            ArchiveLayout.Hash32),
        entry: 23341,
        digest: "180A92B027105C4EF176E1C0C31F55763B99AE0E9ED6F13D93EA84F641C3DC6A",
        // Each drink has separate start, sip and finish animations.
        walkLimits: [
            50110, 50111, 50112, // Estus
            50140, 50141, 50142, // Ashen Estus
            50150, 50151, 50152  // Siegbräu
        ],
        dashLimits: []);

    public static readonly ModBuilder Builder = new(Regulation, DrawParams, Drinking);
}
