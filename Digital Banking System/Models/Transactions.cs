namespace Digital_Banking_System.Models
{
    public class Transactions
    {
        public  int  Id { get; set; }
        public int? SenderAccountId { get; set; }
        public Accounts? SenderAccount { get; set; } = null!;
        public int? ReceiverAccountId { get; set; }
        public Accounts? ReceiverAccount { get; set; } = null!;
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; } 
        public  DateTime  CreatedAt { get; set; }
        public  string  Description { get; set; } =string.Empty;
    }
}
