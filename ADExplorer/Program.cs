using System;
using ADExplorer.Commands;
using ADExplorer.Helpers;

namespace ADExplorer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string command = ArgumentParser.GetCommand(args);

            switch(command)
            {
                case "domain":
                    DomainCommand.Run();
                    break;
                case "users":
                    UserCommand.Run();
                    break;

                default:
                    PrintUsage();
                    break;
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("ADExplorer.exe domain\n" +
                              "ADExplorer.exe users");
        }
    }
}