using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IExchangeRepository<TEntity> : IRepository<TEntity> where TEntity : IBaseModel
    {
    }
}
