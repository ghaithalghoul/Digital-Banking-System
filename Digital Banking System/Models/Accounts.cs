namespace Digital_Banking_System.Models
{
    public class Accounts
    {
        public int Id { get; set; }
        public string? Nickname { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public int UserId { get; set; }
        public Users User { get; set; } = null!;
        public ICollection<Transactions> SentTransactions { get; set; } =   new List<Transactions>();
        public ICollection<Transactions> ReceivedTransactions { get; set; } = new List<Transactions>();
    }
}
