using DataAccess.Contracts;
using DataAccess.DBContext;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DataAccess.Exceptions;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ShippingProjectContext _Context;
        private readonly DbSet<TEntity> _entities;
        private readonly ILogger<GenericRepository<TEntity>> _logger;
        public GenericRepository(ShippingProjectContext projectContext, ILogger<GenericRepository<TEntity>> logger)
        {
            _Context = projectContext;
            _entities = projectContext.Set<TEntity>();
            _logger = logger;
        }
        public bool Add(TEntity entity)
        {
            try
            {
                var opj = _entities.AsNoTracking().FirstOrDefault(e => e.Id == entity.Id);
                if (opj is null)
                {
                    _entities.Add(entity);
                }
                else
                {
                    //_entities.Attach(opj);
                    //_entities.Attach(entity);
                    //_Context.Entry(entity).CurrentValues.SetValues(entity);
                    _Context.Entry(entity).State = EntityState.Modified;
                }
                _Context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool Delete(Guid Id)
        {
            try
            {
                var entity = _entities.Find(Id);

                if (entity is null)
                {
                    return false;
                }

                entity.CurrentState = 0;

                if (Add(entity))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new DataAccessExcaptions(ex, "", _logger);
            }

        }

        public TEntity Get(Guid Id)
        {
            try
            {
                var entity = _entities.AsNoTracking().FirstOrDefault(e => e.Id == Id);

                if (entity is null)
                {
                    throw new DataAccessExcaptions(new KeyNotFoundException($"Entity with Id {Id} was not found."),
                 "NotFound404", _logger);
                }

                return entity;
            }
            catch (Exception ex)
            {
                throw new DataAccessExcaptions(ex, "NotFound404", _logger);
            }
        }
        public List<TEntity> Get()
        {
            try
            {
                var entity = _entities.Where(x => x.CurrentState == 1).ToList();

                return entity;
            }
            catch (Exception ex)
            {
                throw new DataAccessExcaptions(ex, "NotFound404", _logger);
            }
        }

        public TEntity GetFirstOrDefault(Expression<Func<TEntity, bool>> filter, bool includeInactive = false)
        {
            try
            {
                return _entities.Where(filter).AsNoTracking().FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessExcaptions(ex, "", _logger);
            }
        }

        public List<TEntity> GetList(Expression<Func<TEntity, bool>> filter, bool includeInactive = false)
        {
            try
            {
                return _entities.Where(filter).AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                throw new DataAccessExcaptions(ex, "", _logger);
            }
        }
    }
}
