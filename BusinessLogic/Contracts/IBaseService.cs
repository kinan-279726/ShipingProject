using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Contracts
{
    public interface IBaseService<TEntity , Dto> where TEntity : BaseEntity 
    {
        public  Dto Get(Guid Id);

        public List<Dto> Get();

        public Task<bool>  Add(Dto entity);

        public Task<bool>  Delete(Guid Id);
    }
}
