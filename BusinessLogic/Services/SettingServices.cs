using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using DataAccess.Contracts;
using Domain.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Services
{
    public class SettingServices : BaseService<TbSetting , SettingDto> , ISetting
    {
        public SettingServices(IGenericRepository<TbSetting> repository, IMapper mapper, IUser user) : base(repository, mapper, user)
        {
        }
    }
}
