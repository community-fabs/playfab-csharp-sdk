namespace CommunityFabs.NET.Generator;

internal class CommandArguments
{
    public required string OutputDirectory { get; set; }
    public required int LegacyOffset { get; set; }

    public static CommandArguments Parse(string[] args)
    {
        var commandArgs = new CommandArguments() {
            OutputDirectory = string.Empty,
            LegacyOffset = 0
        };

        foreach (var arg in args)
        {
            if (arg.StartsWith("--out="))
            {
                commandArgs.OutputDirectory = arg.Substring("--out=".Length);
            } else if (arg.StartsWith("--legacy-offset="))
            {
                var offsetArg = arg.Substring("--legacy-offset=".Length);
                if (string.IsNullOrEmpty(offsetArg))
                {
                    continue;
                }
                if (!int.TryParse(offsetArg, out int offset))
                {
                    throw new ArgumentException($"--legacy-offset expects a whole number, got '{offsetArg}'.");
                }
                commandArgs.LegacyOffset = offset;
            }
        }
        if (string.IsNullOrEmpty(commandArgs.OutputDirectory))
        {
            commandArgs.OutputDirectory = Path.Combine(Utils.GetProjectRoot(), "..");
        }
        return commandArgs;
    }
}
