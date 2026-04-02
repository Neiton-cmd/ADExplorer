using System;
using System.Collections.Generic;
using System.Text;

namespace ADExplorer.Models
{
    internal class ComputerInfo
    {
        public string Name { get; init; } = string.Empty;
        public string DnsHostName { get; init; } = string.Empty;
        public string OperatingSystem { get; init; } = string.Empty;
        public string IpAddress { get; init; } = string.Empty;

        public override string ToString()
        {
            return
                $"Name            : {Name}\n" +
                $"DnsHostName     : {DnsHostName}\n" +
                $"OperatingSystem : {OperatingSystem}\n" +
                $"IpAddress       : {IpAddress}\n";
        }
    }
}
