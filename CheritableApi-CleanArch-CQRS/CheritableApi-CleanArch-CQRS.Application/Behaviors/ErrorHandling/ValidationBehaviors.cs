using FluentValidation;
using MediatR;

namespace CheritableApi_CleanArch_CQRS.Application.Behaviors.ErrorHandling
{
    public class ValidationBehaviors<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) :
        IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> validators = validators;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if(!validators.Any())
                return await next(cancellationToken);

            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll
                (validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                    .SelectMany(r => r.Errors)
                    .Where(f => f != null)
                    .GroupBy(
                         x => x.PropertyName,
                         x => x.ErrorMessage,
                         (propertyName, errorMessages) => new { 
                             PropertyName = propertyName, 
                             ErrorMessages = errorMessages.ToArray() 
                         })
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessages);

            if (failures.Count != 0)
            {
                throw new CustromValidationException(failures);
            }

            return await next(cancellationToken);
        }
    }
}
