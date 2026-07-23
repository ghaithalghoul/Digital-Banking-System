namespace Digital_Banking_System.Dto
{
    public class TransferDto
    {
        public int SenderAccountId { get; set; }
        public int ReceiverAccountId { get; set; }

        public decimal Amount { get; set; }
    }
}
