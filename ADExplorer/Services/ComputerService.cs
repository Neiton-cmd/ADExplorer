using ADExplorer.Models;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Net;

namespace ADExplorer.Services
{
    internal class ComputerService
    {
        public static List<ComputerInfo> GetCurrentDomainComputers()
        {
            using DirectoryEntry rootDse = new DirectoryEntry("LDAP://RootDSE");
            string domainDn = rootDse.Properties["defaultNamingContext"].Value?.ToString() ?? string.Empty;

            using DirectoryEntry domain = new DirectoryEntry($"LDAP://{domainDn}");
            using DirectorySearcher searcher = new DirectorySearcher(domain);

            searcher.Filter = "(objectCategory=computer)";
            searcher.PageSize = 1000;

            searcher.PropertiesToLoad.Add("cn");
            searcher.PropertiesToLoad.Add("dNSHostName");
            searcher.PropertiesToLoad.Add("operatingSystem");

            List<ComputerInfo> computers = new List<ComputerInfo>();

            foreach (SearchResult result in searcher.FindAll())
            {
                string dnsHostName = GetSearchResultProperty(result, "dNSHostName");

                computers.Add(new ComputerInfo
                {
                    Name = GetSearchResultProperty(result, "cn"),
                    DnsHostName = dnsHostName,
                    OperatingSystem = GetSearchResultProperty(result, "operatingSystem"),
                    IpAddress = ResolveIpAddress(dnsHostName)
                });
            }

            return computers;
        }

        private static string GetSearchResultProperty(SearchResult result, string propertyName)
        {
            return result.Properties[propertyName]?.Count > 0
                ? result.Properties[propertyName][0]?.ToString() ?? string.Empty
                : string.Empty;
        }

        private static string ResolveIpAddress(string hostName)
        {
            if (string.IsNullOrWhiteSpace(hostName))
            {
                return string.Empty;
            }

            try
            {
                IPHostEntry hostEntry = Dns.GetHostEntry(hostName);

                foreach (IPAddress ip in hostEntry.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch
            {
                // ignore DNS resolution failures
            }

            return string.Empty;
        }
    }
}