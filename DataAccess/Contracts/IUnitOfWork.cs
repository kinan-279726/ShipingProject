using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Contracts
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;

        Task BeginTransactionAsync();

        Task CommitAsync();

        Task RollbackAsync();

        Task<int> SaveChangesAsync();
    }
}
