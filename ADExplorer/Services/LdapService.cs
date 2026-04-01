using ADExplorer.Models;
using System.DirectoryServices;

namespace ADExplorer.Services
{
    internal class LdapService
    {
        public static void TestConnection(string domain, string domainController)
        {
            try
            {
                using DirectoryEntry entry = new DirectoryEntry($"LDAP://{domainController}/{domain}");

                Console.WriteLine("Connected");
                Console.WriteLine("Path: " + entry.Path);
                object? name = entry.Properties["name"].Value;
                Console.WriteLine("[+] Name: " + (name ?? "null"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to Active Directory: {ex.Message}");
            }
        }
        public static DomainInfo GetCurrentDomain()
        {
            using DirectoryEntry rootDse = new DirectoryEntry("LDAP://RootDSE");

            return new DomainInfo
            {
                DefaultNamingContext = GetProperty(rootDse, "defaultNamingContext"),
                ConfigurationNamingContext = GetProperty(rootDse, "configurationNamingContext"),
                SchemaNamingContext = GetProperty(rootDse, "schemaNamingContext"),
                RootDomainNamingContext = GetProperty(rootDse, "rootDomainNamingContext"),
                DnsHostName = GetProperty(rootDse, "dnsHostName")
            };
        }
        private static string GetProperty(DirectoryEntry entry, string propertyName)
        {
            return entry.Properties[propertyName]?.Value?.ToString() ?? string.Empty;
        }
    }
}
