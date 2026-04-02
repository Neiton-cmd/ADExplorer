
using System;
using ADExplorer.Models;
using System.Collections.Generic;
using System.DirectoryServices;

namespace ADExplorer.Services
{
    internal class GroupService
    {
        public static List<GroupInfo> GetCurrentDomainGroups()
        {
            using DirectoryEntry rootDse = new DirectoryEntry("LDAP://RootDSE");
            string domainDn = rootDse.Properties["defaultNamingContext"].Value?.ToString() ?? string.Empty;

            using DirectoryEntry domain = new DirectoryEntry($"LDAP://{domainDn}");
            using DirectorySearcher searcher = new DirectorySearcher(domain);

            searcher.Filter = "(objectCategory=group)";
            searcher.PageSize = 1000;

            searcher.PropertiesToLoad.Add("cn");
            searcher.PropertiesToLoad.Add("sAMAccountName");
            searcher.PropertiesToLoad.Add("distinguishedName");

            List<GroupInfo> groups = new List<GroupInfo>();

            foreach (SearchResult result in searcher.FindAll())
            {
                groups.Add(new GroupInfo
                {
                    Name = GetSearchResultProperty(result, "cn"),
                    SamAccountName = GetSearchResultProperty(result, "sAMAccountName"),
                    DistinguishedName = GetSearchResultProperty(result, "distinguishedName")
                });
            }

            groups.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

            return groups;
        }


        private static string GetSearchResultProperty(SearchResult result, string propertyName)
        {
            return result.Properties[propertyName]?.Count > 0
                ? result.Properties[propertyName][0]?.ToString() ?? string.Empty
                : string.Empty;
        }
        public static List<GroupMemberInfo> GetGroupMembers(string groupName)
        {
            using DirectoryEntry rootDse = new DirectoryEntry("LDAP://RootDSE");
            string domainDn = rootDse.Properties["defaultNamingContext"].Value?.ToString() ?? string.Empty;

            using DirectoryEntry domain = new DirectoryEntry($"LDAP://{domainDn}");
            using DirectorySearcher searcher = new DirectorySearcher(domain);

            searcher.Filter = $"(&(objectCategory=group)(cn={groupName}))";
            searcher.PropertiesToLoad.Add("member");

            SearchResult? result = searcher.FindOne();

            List<GroupMemberInfo> members = new List<GroupMemberInfo>();

            if (result == null || !result.Properties.Contains("member"))
            {
                return members;
            }

            foreach (object member in result.Properties["member"])
            {
                string dn = member?.ToString() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(dn))
                {
                    continue;
                }

                using DirectoryEntry entry = new DirectoryEntry($"LDAP://{dn}");

                members.Add(new GroupMemberInfo
                {
                    Type = GetObjectType(entry),
                    Name = entry.Properties["cn"]?.Value?.ToString() ?? string.Empty,
                    SamAccountName = entry.Properties["sAMAccountName"]?.Value?.ToString() ?? string.Empty,
                    DistinguishedName = entry.Properties["distinguishedName"]?.Value?.ToString() ?? string.Empty
                });
            }

            return members;
        }
        private static string GetObjectType(DirectoryEntry entry)
        {
            if (!entry.Properties.Contains("objectClass"))
            {
                return "unknown";
            }

            foreach (object objClass in entry.Properties["objectClass"])
            {
                string value = objClass?.ToString()?.ToLower() ?? string.Empty;

                if (value == "computer")
                    return "computer";

                if (value == "group")
                    return "group";

                if (value == "user")
                    return "user";
            }

            return "unknown";
        }
    }
}