using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.SequenceNumberCommand
{
    public class SequenceNumberCommand : IRequest<int>
    {
        public string Prefix { get; set; }
        public SequenceNumberType SequenceNumberType { get; set; }
    }

    internal class SequenceNumberCommandHandler : IRequestHandler<SequenceNumberCommand, int>
    {
        private readonly SemaphoreSlim _semaphoreSlim = new(1);
        private readonly IExchangeRepository<SequenceNumber> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public SequenceNumberCommandHandler(IExchangeRepository<SequenceNumber> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<int> Handle(SequenceNumberCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _semaphoreSlim.WaitAsync(cancellationToken);
                var currentSequence = await _repository.GetEntityByIdAsync(request.Prefix, request.SequenceNumberType.ToString()) ??
                                      new SequenceNumber
                                      {
                                          CreatedDateTime = _dateTimeProvider.UtcNow,
                                          LastModifiedDateTime = _dateTimeProvider.UtcNow,
                                          Id = request.Prefix,
                                          Sequence = 0,
                                          Type = request.SequenceNumberType
                                      };
                currentSequence.Sequence++;
                await _repository.UpdateEntityAsync(currentSequence);
                return currentSequence.Sequence;
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }
    }
}
