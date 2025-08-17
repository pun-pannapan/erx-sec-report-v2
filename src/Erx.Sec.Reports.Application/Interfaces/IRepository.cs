using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IRepository<TEntity> where TEntity : IBaseModel
    {
        Task<TEntity> GetEntityByIdAsync(string id, TimeSpan? expiry = null);
        Task<TEntity> GetEntityByIdAsync(string id, string partitionKey, TimeSpan? expiry = null);
        Task CreateEntityAsync(params TEntity[] entities);
        Task UpdateEntityAsync(params TEntity[] entities);
        Task DeleteAsync(string id, string partitionKey);
        Task<IQueryable<TEntity>> QueryAsync(Func<TEntity, bool> predicate = null);

        IAsyncEnumerable<List<TEntity>> QueryDefinitionPascalCaseAsyncEnumerable(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default);

        Task<IQueryable<TEntity>> QueryDefinitionAsync(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default);

        IAsyncEnumerable<List<TEntity>> QueryDefinitionAsyncEnumerable(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default);
    }
}
