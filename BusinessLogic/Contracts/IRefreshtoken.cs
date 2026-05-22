using BusinessLogic.Dtos;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Contracts
{
    public interface IRefreshtoken : IBaseService<TbRefreshTokens, RefreshTokensDto>
    {
        public Task<RefreshTokensDto> GetByToken(string token);

        public Task<bool> Refresh(RefreshTokensDto tokensDto);
    }
}
