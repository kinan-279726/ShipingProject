using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using DataAccess.Contracts;
using Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Services
{
    public class CountryServices : BaseService<TbCountry , CountryDto> , ICountry
    {
        public CountryServices(IGenericRepository<TbCountry> repository , IMapper mapper, IUser user) : base(repository , mapper , user)
        {
        }
    }
}
