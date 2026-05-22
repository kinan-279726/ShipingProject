using DataAccess.Contracts;
using DataAccess.DBContext;
using Domain.Models;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly ShippingProjectContext _context;
        private readonly ConcurrentDictionary<Type, object> _repo = new();
        private IDbContextTransaction _transaction;
        private readonly ILoggerFactory _loggerFactory;

        public UnitOfWork(ShippingProjectContext shippingProjectContext , ILoggerFactory loggerFactory)
        {
            _context = shippingProjectContext;
            _loggerFactory = loggerFactory;
        }
        public async Task BeginTransactionAsync()
            => _transaction = await _context.Database.BeginTransactionAsync();

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();

            if (_transaction is not null) await _transaction.CommitAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if(_transaction is not null )
            {
                await _transaction.DisposeAsync();
            }
            await _context.DisposeAsync();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            return (IGenericRepository<TEntity>)_repo.GetOrAdd(
                typeof(TEntity),
                _ => new GenericRepository<TEntity>
                (
                    _context ,_loggerFactory.CreateLogger<GenericRepository<TEntity>>())
                );
        }

        public async Task RollbackAsync() => await _transaction?.RollbackAsync()!;

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
