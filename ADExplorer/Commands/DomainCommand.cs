

using ADExplorer.Models;
using ADExplorer.Services;

namespace ADExplorer.Commands
{
    internal class DomainCommand
    {
        public static void Run()
        {
            DomainInfo info = LdapService.GetCurrentDomain();

            Console.WriteLine("[+] Domain Information");
            Console.WriteLine(info);
        }
    }
}
