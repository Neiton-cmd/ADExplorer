namespace ADExplorer.Models
{
    internal class GroupMemberInfo
    {
        public string Type { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string SamAccountName { get; init; } = string.Empty;
        public string DistinguishedName { get; init; } = string.Empty;

        public override string ToString()
        {
            return
                $"Type              : {Type}\n" +
                $"Name              : {Name}\n" +
                $"SamAccountName    : {SamAccountName}\n" +
                $"DistinguishedName : {DistinguishedName}\n";
        }
    }
}
