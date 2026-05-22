using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using DataAccess.Contracts;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Services
{
    public class BaseService<TEntity , Dto> : IBaseService<TEntity , Dto> where TEntity : BaseEntity 
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;
        private readonly IUser _user;
        private readonly IUnitOfWork _unitOfWork;
        public BaseService(IGenericRepository<TEntity> repository , IMapper mapper, IUser user)
        {
            _mapper = mapper;
            _repository = repository;
            _user = user;
        }
        public BaseService(IUnitOfWork unitOfWork, IMapper mapper, IUser user)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _repository = unitOfWork.Repository<TEntity>();
            _user = user;
        }
        public async Task<bool> Add(Dto entity)
        {
            try
            {
                var opj = _mapper.Map<TEntity>(entity);
                opj.UpdatedDate = DateTime.Now;
                opj.UpdatedBy = await _user.GetCurrenUser();
                opj.CreatedDate = DateTime.Now;
                opj.CreatedBy = await _user.GetCurrenUser(); 
                opj.CurrentState = 1;
                return _repository.Add(opj);
            }

            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }

        public async Task<bool> Delete(Guid Id)
        {
            var opj = _repository.Get(Id);
            opj.UpdatedDate = DateTime.Now;
            opj.UpdatedBy = await _user.GetCurrenUser();
            opj.CurrentState = 0;

            return _repository.Add(opj);
        }

        public List<Dto> Get()
        {
           
            return _mapper.Map <List<TEntity>  ,List<Dto>>((List<TEntity>)_repository.Get().Where(e => e.CurrentState == 1));
        }

        public Dto Get(Guid Id)
        {
            var opj = _repository.GetFirstOrDefault(e => (e.CurrentState == 1 ));
            return _mapper.Map<TEntity, Dto>(opj);
        }
    }
}
