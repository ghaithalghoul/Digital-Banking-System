namespace Digital_Banking_System.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gmail { get; set; } = string.Empty;
        public string PasswordHashed { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
        public DateTime CreatedAt { get; set; }
        public ICollection<Accounts> Accounts { get; set; } =   new List<Accounts>();
        public ICollection<RefreshTokens> RefreshTokens { get; set; } = [];
        public ICollection<UserPermissions> UserPermissions { get; set; } = [];
        public ICollection<AuditLogs> AuditLogs { get; set; } = [];
        

        
    }
}
