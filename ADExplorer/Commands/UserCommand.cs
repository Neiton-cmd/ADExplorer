using ADExplorer.Models;
using ADExplorer.Services;


namespace ADExplorer.Commands
{
    internal class UserCommand
    {
        public static void Run()
        {
            List<UserInfo> users = UserService.GetCurrentDomainUsers();

            Console.WriteLine("[+] User Information");

            foreach (UserInfo user in users)
            {
                Console.WriteLine(user);
            }
        }
    }
}
