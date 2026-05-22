using BusinessLogic.Dtos;
using Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Contracts
{
    public interface IUsersSender : IBaseService<TbUsersSender , UsersSenderDto>
    {
        public bool AddSender(UsersSenderDto user);
    }
}
