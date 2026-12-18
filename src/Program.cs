using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
try
{
    bool test = args.Length == 3 && args[2] == "--test";
    if (!test && args.Length != 2) throw new ArgumentException("Expected GamePath OutputDirectory [--test].");
    var files = Directory.GetFiles("patches", "*.csv");
    var result = Game.Builder.Build(args[0], args[1], files);
    if (test) Verify.Build(result);
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine($"Build failed: {error.Message}");
    return 1;
}
