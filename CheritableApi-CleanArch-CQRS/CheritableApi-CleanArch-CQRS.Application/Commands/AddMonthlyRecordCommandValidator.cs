using FluentValidation;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public class AddMonthlyRecordCommandValidator : AbstractValidator<AddMonthlyRecordCommand>
    {
        public AddMonthlyRecordCommandValidator() 
        {
            RuleFor(x => x.MonthlyRecordRequest.MemberId)
                .NotEmpty().WithErrorCode("Must Write Id");

            RuleFor(x => x.MonthlyRecordRequest.Month)
                .NotEmpty().WithErrorCode("Must Write Month");

            RuleFor(x => x.MonthlyRecordRequest.Amount)
                .NotEmpty().WithErrorCode("Must Write Amount");

            RuleFor(x => x.MonthlyRecordRequest.Year)
             .NotEmpty().WithErrorCode("Must Write Year");
        }
    }
}
