namespace HelpDeskIA.Web.Commands;

public static class CommandLineCommand
{
    public static bool IsSeedCommand(string[] args)
    {
        return args.Length > 0
            && (args[0].Equals("seed:roles", StringComparison.OrdinalIgnoreCase)
                || args[0].Equals("seed:admin", StringComparison.OrdinalIgnoreCase));
    }
}
