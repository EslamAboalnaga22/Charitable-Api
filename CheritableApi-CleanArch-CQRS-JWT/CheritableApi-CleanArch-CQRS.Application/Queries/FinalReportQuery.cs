using AutoMapper;
using AutoMapper.Execution;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record FinalReportQuery(string UserId) : IRequest<FinalReportDetails>;

    public class FinalReportHandler(IMapper mapper, IAllService<ApplicationUser> allServiceUser, IAllService<Donation> allServiceDonation, IAllService<Expense> allServiceExpense, IAllService<MonthlySupport> allServiceSupport, IAllService<MonthlyRecord> allServiceRecord, UserManager<ApplicationUser> userManager) : 
        IRequestHandler<FinalReportQuery, FinalReportDetails>

    {
        private readonly IMapper mapper = mapper;
        private readonly IAllService<ApplicationUser> allServiceUser = allServiceUser;
        private readonly IAllService<Donation> allServiceDonation = allServiceDonation;
        private readonly IAllService<Expense> allServiceExpense = allServiceExpense;
        private readonly IAllService<MonthlySupport> allServiceSupport = allServiceSupport;
        private readonly IAllService<MonthlyRecord> allServiceRecord = allServiceRecord;
        private readonly UserManager<ApplicationUser> userManager = userManager;
        public async Task<FinalReportDetails> Handle(FinalReportQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByIdAsync(request.UserId);

            var userDetails = mapper.Map<UserDetails>(user);


            var donationAmount = await allServiceDonation.GetAmount();
            var expenseAmount = await allServiceExpense.GetAmount();
            var monthlySupportAmount = await allServiceSupport.GetAmount();
            var monthlyRecordAmount = await allServiceRecord.GetAmount();

            var finalAmount = donationAmount - expenseAmount - monthlySupportAmount + monthlyRecordAmount;



            // Total every month amount for all monthlyrecords
            var monthlyRecords = await allServiceRecord.GetAll();
            var resultmonthlyRecords = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);
            var monthlyTotals = resultmonthlyRecords.GroupBy(x => x.Month).Select(g => new
            {
                Month = g.Key,
                Amount = g.Select(x => x.Amount).Sum()
            });


            // Total every month amount for every family
            var members = await allServiceUser.GetAll();
            var resultmembers = mapper.Map<IEnumerable<UserDetails>>(members);
            var familiesWithTotalAmount = resultmembers.GroupBy(x => x.FamilyName).Select(g => new
            {
                FamilyName = g.Key,
                Amount = g.Select(x => x.MonthlyRecords.Select(y => y.Amount))
                                                        .SelectMany(x => x).Sum()
            });


            // Total every month amount for all monthlySupports
            var monthlySupports = await allServiceSupport.GetAll();
            var resultMonthlySupports = mapper.Map<IEnumerable<MonthlySupportDetails>>(monthlySupports);
            var monthlySupportTotals = resultMonthlySupports.GroupBy(x => x.Month).Select(g => new
            {
                Month = g.Key,
                Amount = g.Select(x => x.Amount).Sum()
            });


            var result = new FinalReportDetails
            {
                DonationAmount = donationAmount,
                ExpenseAmount = expenseAmount,
                MonthlySupportAmount = monthlySupportAmount,
                MonthlyRecordAmount = monthlyRecordAmount,
                FinalAmount = finalAmount,
                MonthlyTotals = monthlyTotals.Select(x => (x.Month, x.Amount)),
                FamiliesWithTotalAmount = familiesWithTotalAmount.Select(x => (x.FamilyName, x.Amount)),
                MonthlySupportTotals = monthlySupportTotals.Select(x => (x.Month, x.Amount)),
                UserDetails = userDetails
            };

            return result;
        }
    }
}