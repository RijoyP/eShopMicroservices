using BuildingBlocks.CQRS;
using FluentValidation;
using MediatR;

namespace BuildingBlocks.Behaviors
{
    public class ValidationBehaviors<TRequest, TResponse>
          (IEnumerable<IValidator<TRequest>> validators) 
          : IPipelineBehavior<TRequest, TResponse> 
          where TRequest : ICommand<TRequest>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TRequest>(request);

            var validationResult = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResult.Where(v => v.Errors.Any()).Select(o => o.Errors).ToList();

            if(failures.Any())
            {
                throw new ValidationException(failures.ToString());
            }
            return await next();
        }
    }
}
