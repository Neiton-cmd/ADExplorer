namespace ADExplorer.Models
{
    internal class DomainInfo
    {
        public string DefaultNamingContext { get; init; } = string.Empty;
        public string ConfigurationNamingContext { get; init; } = string.Empty;
        public string SchemaNamingContext { get; init; } = string.Empty;
        public string RootDomainNamingContext { get; init; } = string.Empty;
        public string DnsHostName { get; init; } = string.Empty;

        public override string ToString()
        {
            return
                $"DefaultNamingContext      : {DefaultNamingContext}\n" +
                $"ConfigurationNamingContext: {ConfigurationNamingContext}\n" +
                $"SchemaNamingContext       : {SchemaNamingContext}\n" +
                $"RootDomainNamingContext   : {RootDomainNamingContext}\n" +
                $"DnsHostName               : {DnsHostName}";
        }
    }
}
