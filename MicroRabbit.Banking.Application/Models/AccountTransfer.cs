namespace MicroRabbit.Banking.Application.Models
{
    public class AccountTransfer
    {
        public int FromAccount { get; set; }
        public int toAccount { get; set; }
        public decimal Amount { get; set; }
    }
}
