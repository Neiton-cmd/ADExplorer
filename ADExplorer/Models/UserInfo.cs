using System;
using System.Collections.Generic;
using System.Text;

namespace ADExplorer.Models
{
    internal class UserInfo
    {
        public string Name { get; init; } = string.Empty;
        public string SamAccountName { get; init; } = string.Empty;
        public string UserPrincipalName { get; init; } = string.Empty;

        public override string ToString()
        {
            return
                $"Name              : {Name}\n" +
                $"SamAccountName    : {SamAccountName}\n" +
                $"UserPrincipalName : {UserPrincipalName}\n";
        }
    }
}
