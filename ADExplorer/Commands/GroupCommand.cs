using System;
using System.Collections.Generic;
using ADExplorer.Models;
using ADExplorer.Services;

namespace ADExplorer.Commands
{
    internal class GroupCommand
    {
        public static void Run()
        {
            List<GroupInfo> groups = GroupService.GetCurrentDomainGroups();

            Console.WriteLine("[+] Group Information");

            foreach (GroupInfo group in groups)
            {
                Console.WriteLine(group);
            }
        }
        public static void Members(string groupName)
        {
            List<GroupMemberInfo> members = GroupService.GetGroupMembers(groupName);

            Console.WriteLine($"[+] Members of {groupName}");

            if (members.Count == 0)
            {
                Console.WriteLine("[!] No members found or group does not exist.");
                return;
            }

            foreach (GroupMemberInfo member in members)
            {
                Console.WriteLine(member);
            }
        }
    }
}