using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Contracts
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        TEntity Get(Guid Id);

        List<TEntity> Get();

        bool Add(TEntity entity);

        bool Delete(Guid Id);

        TEntity GetFirstOrDefault(Expression<Func<TEntity, bool>> filter, bool includeInactive = false);

        List<TEntity> GetList(Expression<Func<TEntity, bool>> filter, bool includeInactive = false);
    }
}
