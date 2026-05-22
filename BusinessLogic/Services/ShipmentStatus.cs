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
    public class ShipmentStatusServices : BaseService<TbShipmentStatus , ShipmentStatusDto> , IShipmentStatus
    {
        public ShipmentStatusServices(IGenericRepository<TbShipmentStatus> repository, IMapper mapper, IUser user) : base(repository, mapper, user)
        {
        }
    }
}
