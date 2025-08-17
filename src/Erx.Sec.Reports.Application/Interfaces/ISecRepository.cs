using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ISecRepository<TEntity> : IRepository<TEntity> where TEntity : IBaseModel
    {
    }
}
