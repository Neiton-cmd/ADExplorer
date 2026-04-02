using System;
using System.Collections.Generic;
using System.Text;

namespace ADExplorer.Helpers
{
    internal class ArgumentParser
    {
        public static string GetCommand(string[] args)
        {
            if (args.Length == 0)
            {
                return string.Empty;
            }

            return args[0].ToLower();
        }

        public static string GetArgumentValue(string[] args, string flag)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == flag && i + 1 < args.Length)
                {
                    return args[i + 1];
                }
            }

            return string.Empty;
        }
        public static bool HasFlag(string[] args, string flag)
        {
            foreach (string arg in args)
            {
                if (arg.Equals(flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
        public static string GetArgument(string[] args, int index)
        {
            if (args.Length > index)
            {
                return args[index];
            }

            return string.Empty;
        }
    }
}
