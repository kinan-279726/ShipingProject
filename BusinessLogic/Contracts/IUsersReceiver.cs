using BusinessLogic.Dtos;
using Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Contracts
{
    public interface IUsersReceiver : IBaseService<TbUsersReceiver , UsersReceiverDto>
    {
        public bool AddReceiver(UsersReceiverDto user);
    }
}
