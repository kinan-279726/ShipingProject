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

namespace BusinessLogic.Services
{
    public class CarrierServices : BaseService<TbCarrier , CarrierDto> , ICarrier
    {
        public CarrierServices(IGenericRepository<TbCarrier> repository , IMapper mapper , IUser user) : base(repository , mapper , user)
        {
        }
    }
}
