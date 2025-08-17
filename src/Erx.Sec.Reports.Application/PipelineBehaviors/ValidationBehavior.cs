using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ValidationException = FluentValidation.ValidationException;

namespace Erx.Sec.Reports.Application.PipelineBehaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        private readonly ILogger _logger;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators, ILogger logger)
        {
            _validators = validators;
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var failures = new List<ValidationFailure>();
            foreach (var validator in _validators)
            {
                var results = await validator.ValidateAsync(request, cancellationToken);
                if (!results.Errors.Any()) continue;

                failures.AddRange(results.Errors);
            }

            if (!failures.Any()) return await next();

            var exception = new ValidationException(failures);
            _logger
                .ForContext("Request", request, true)
                .Error(exception, "Request invalid for {Type}", typeof(TRequest).Name);
            throw exception;
        }
    }
}
