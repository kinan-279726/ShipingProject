using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using DataAccess.Contracts;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BusinessLogic.Services
{
    public class UsersReceiverServices : BaseService<TbUsersReceiver , UsersReceiverDto> , IUsersReceiver
    {
        IHttpContextAccessor _httpContextAccessor;
        IUnitOfWork _unitOfWork;
        public UsersReceiverServices(IGenericRepository<TbUsersReceiver> repository, IMapper mapper, IUser user, IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork) : base(unitOfWork, mapper, user)
        {
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
        }

        public bool AddReceiver(UsersReceiverDto user)
        {
            UsersReceiverDto userOldData = null;
            var session = _httpContextAccessor.HttpContext?.Session;

            var existingData = session.GetString("UserReceiverData");

            if (!string.IsNullOrEmpty(existingData))
            {
                userOldData = JsonSerializer.Deserialize<UsersReceiverDto>(existingData); 
            }

            if(userOldData is null)
            {

                var userUpdatedData = JsonSerializer.Serialize(user);
                session.SetString("UserReceiverData", userUpdatedData);
            }
            else
            {
                session.SetString("UserReceiverData", JsonSerializer.Serialize(user));
            }
            return true;
        }
    }
}
