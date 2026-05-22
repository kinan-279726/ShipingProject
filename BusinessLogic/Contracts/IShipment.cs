using BusinessLogic.Dtos;
using Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Contracts
{
    public interface IShipment : IBaseService<TbShipment , ShipmentDto>
    {
        public Task<ShipmentDto> AddShipment(ShipmentDto shipment);

        public Task<List<ShipmentDto>> GetShipment();
    }
}
