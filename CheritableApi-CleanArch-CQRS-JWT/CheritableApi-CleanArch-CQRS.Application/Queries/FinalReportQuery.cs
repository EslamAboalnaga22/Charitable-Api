using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record FinalReportQuery() : IRequest<FinalReportDetails>;

    public class FinalReportHandler(IAllService<Donation> allServiceDonation, IAllService<Expense> allServiceExpense, IAllService<MonthlySupport> allServiceSupport, IAllService<MonthlyRecord> allServiceRecord) : 
        IRequestHandler<FinalReportQuery, FinalReportDetails>
    {
        private readonly IAllService<Donation> allServiceDonation = allServiceDonation;
        private readonly IAllService<Expense> allServiceExpense = allServiceExpense;
        private readonly IAllService<MonthlySupport> allServiceSupport = allServiceSupport;
        private readonly IAllService<MonthlyRecord> allServiceRecord = allServiceRecord;

        public async Task<FinalReportDetails> Handle(FinalReportQuery request, CancellationToken cancellationToken)
        {
            var donationAmount = await allServiceDonation.GetAmount();
            var expenseAmount = await allServiceExpense.GetAmount();
            var monthlySupportAmount = await allServiceSupport.GetAmount();
            var monthlyRecordAmount = await allServiceRecord.GetAmount();

            var finalAmount = donationAmount - expenseAmount - monthlySupportAmount + monthlyRecordAmount;

            var result = new FinalReportDetails
            {
                DonationAmount = donationAmount,
                ExpenseAmount = expenseAmount,
                MonthlySupportAmount = monthlySupportAmount,
                MonthlyRecordAmount = monthlyRecordAmount,
                FinalAmount = finalAmount
            };

            return result;
        }
    }
}