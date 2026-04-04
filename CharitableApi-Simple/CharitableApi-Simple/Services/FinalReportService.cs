using CharitableApi_Simple.Data;
using CharitableApi_Simple.DTOs.Response;

namespace CharitableApi_Simple.Services
{
    public class FinalReportService(AppDbContext context) : IFinalReportService
    {
        private readonly AppDbContext context = context;


        public FinalReportDetails GetAllAmount()
        {
            var donationAmount = context.Donations.Select(x => x.Amount).Sum(); 

            var expenseAmount = context.Expenses.Select(x => x.Amount).Sum();

            var monthlySupportAmount = context.MonthlySupports.Select(x => x.Amount).Sum();

            var monthlyRecordAmount = context.MonthlyRecords.Select(x => x.Amount).Sum();

            var finalAmount = donationAmount - expenseAmount - monthlySupportAmount + monthlyRecordAmount;

            return new FinalReportDetails
            {
                DonationAmount = donationAmount,
                ExpenseAmount = expenseAmount,
                MonthlySupportAmount = monthlySupportAmount,
                MonthlyRecordAmount = monthlyRecordAmount,
                FinalAmount = finalAmount
            };
        }
    }
}
