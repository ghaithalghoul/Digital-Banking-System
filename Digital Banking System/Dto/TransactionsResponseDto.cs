using Digital_Banking_System.Models;
using System.Transactions;

namespace Digital_Banking_System.Dto
{
    public class TransactionsResponseDto
    {
        public List<Transactions?> SentTransactions { get; set; }
        public List<Transactions?> ReceivedTransactions { get; set; }
    }
}
