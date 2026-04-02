using System;
using ADExplorer.Commands;

namespace ADExplorer.Helpers
{
    internal class CommandRouter
    {
        public static void HandleGroupsCommand(string[] args)
        {
            string subCommand = ArgumentParser.GetArgument(args, 1);

            if (subCommand.Equals("members", StringComparison.OrdinalIgnoreCase))
            {
                string groupName = ArgumentParser.GetArgument(args, 2);

                if (string.IsNullOrWhiteSpace(groupName))
                {
                    Console.WriteLine("Usage: ADExplorer.exe groups members \"Group Name\"");
                    return;
                }

                GroupCommand.Members(groupName);
                return;
            }

            GroupCommand.Run();
        }
    }
}