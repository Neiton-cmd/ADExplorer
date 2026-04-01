using ADExplorer.Models;
using System.DirectoryServices;

namespace ADExplorer.Services
{
    internal class UserService
    {
        public static List<UserInfo> GetCurrentDomainUsers()
        {
            using DirectoryEntry rootDse = new DirectoryEntry("LDAP://RootDSE");
            string domainDn = rootDse.Properties["defaultNamingContext"].Value?.ToString() ?? string.Empty;

            using DirectoryEntry domain = new DirectoryEntry($"LDAP://{domainDn}");
            using DirectorySearcher searcher = new DirectorySearcher(domain);

            searcher.Filter = "(&(objectCategory=person)(objectClass=user))";

            searcher.PropertiesToLoad.Add("cn");
            searcher.PropertiesToLoad.Add("sAMAccountName");
            searcher.PropertiesToLoad.Add("userPrincipalName");

            List<UserInfo> users = new List<UserInfo>();

            foreach (SearchResult result in searcher.FindAll())
            {
                users.Add(new UserInfo
                {
                    Name = GetSearchResultProperty(result, "cn"),
                    SamAccountName = GetSearchResultProperty(result, "sAMAccountName"),
                    UserPrincipalName = GetSearchResultProperty(result, "userPrincipalName")
                });
            }

            return users;
        }
        private static string GetSearchResultProperty(SearchResult result, string propertyName)
        {
            return result.Properties[propertyName]?.Count > 0
                ? result.Properties[propertyName][0]?.ToString() ?? string.Empty
                : string.Empty;
        }
    }
}
