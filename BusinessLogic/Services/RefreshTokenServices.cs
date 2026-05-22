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
    public class RefreshTokenServices : BaseService<TbRefreshTokens, RefreshTokensDto>, IRefreshtoken
    {
        IGenericRepository<TbRefreshTokens> _repository;
        IMapper _mapper;
        public RefreshTokenServices(IGenericRepository<TbRefreshTokens> repository, IMapper mapper, IUser user) : base(repository, mapper, user)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async  Task< RefreshTokensDto> GetByToken(string token)
        {
            var refreshToke = _repository.GetFirstOrDefault(t => t.Token == token);

            return _mapper.Map<TbRefreshTokens, RefreshTokensDto>(refreshToke);
        }

        public async Task< bool> Refresh(RefreshTokensDto tokensDto)
        {
            var lstToke = _repository.GetList(a => a.UserId == tokensDto.UserId);

            foreach( var tkn  in lstToke)
            {
                _repository.Delete(tkn.Id);
            }

            var dbToken = _mapper.Map<RefreshTokensDto, TbRefreshTokens>(tokensDto);

            return _repository.Add(dbToken);
        }
    }
}
