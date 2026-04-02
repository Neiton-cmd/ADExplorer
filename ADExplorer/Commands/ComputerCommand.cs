using System;
using System.Collections.Generic;
using ADExplorer.Models;
using ADExplorer.Services;

namespace ADExplorer.Commands
{
    internal class ComputerCommand
    {
        public static void Run()
        {
            List<ComputerInfo> computers = ComputerService.GetCurrentDomainComputers();

            Console.WriteLine("[+] Computer Information");

            foreach (ComputerInfo computer in computers)
            {
                Console.WriteLine(computer);
            }
        }
    }
}