namespace MoneyMoneyMoney.Api.Models
{
    public class LCResponse
    {
        public decimal WeeklyPayment { get; set; }
        public decimal PaybackAmount { get; set; }
        public int NumberOfRepayments { get; set; }
        public decimal AprPercentUsed { get; set; }
    }
}
