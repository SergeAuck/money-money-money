using MoneyMoneyMoney.Api.Models;
using System.Runtime.CompilerServices;

namespace MoneyMoneyMoney.Api.Services
{
    public sealed class LCService
    {
        public const decimal Percentage = 31m; // Example percentage, you can replace this with actual logic to determine the percentage based on the request
        public LCResponse Calculate(LCRequest request)
        {
            //TO DO: validate the request

            int n = request.TermYears * 52; // Number of weekly payments

            decimal weeklyRate = (Percentage / 100m) / 52m;

            decimal weeklyPayment;

            if (weeklyRate == 0m)
            {
                weeklyPayment = request.Amount / n; // If the interest rate is 0, simply divide the amount by the number of payments
            }
            else
            {
                weeklyPayment = (request.Amount * weeklyRate) / (1 - (decimal)Math.Pow(1 + (double)weeklyRate, -n)); // Calculate weekly payment using the annuity formula
            }

            weeklyPayment = Math.Round(weeklyPayment, 2); // Round to 2 decimal places for currency format
            decimal paybackAmount = Math.Round(weeklyPayment * n, 2); // Total amount paid back over the term of the loan

            return new LCResponse             {
                WeeklyPayment = weeklyPayment,
                PaybackAmount = paybackAmount,
                NumberOfRepayments = n,
                AprPercentUsed = Percentage
            };

        }

        private static void Validate(LCRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.Amount), "Amount must be greater than 0.");

            if (request.TermYears <= 0 || request.TermYears > 10)
                throw new ArgumentOutOfRangeException(nameof(request.TermYears), "TermYears must be between 1 and 10.");
        }
    }
}
