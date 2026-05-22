using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using DataAccess.Contracts;
using DataAccess.Exceptions;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BusinessLogic.Services
{
    public class ShipmentServices : BaseService<TbShipment , ShipmentDto> , IShipment
    {
        IHttpContextAccessor _httpContextAccessor;
        IUsersReceiver _usersReceiver;
        IUsersSender _usersSender;
        IUser _user;
        IUnitOfWork _unitOfWork;
        IGenericRepository<TbShipment> _repository;
        IMapper _mapper;
        public ShipmentServices(IGenericRepository<TbShipment> repository, IMapper mapper, IUser user , IHttpContextAccessor httpContextAccessor, IUsersReceiver usersReceiver, IUsersSender usersSender, IUnitOfWork unitOfWork) : base(unitOfWork, mapper, user)
        {
            _httpContextAccessor = httpContextAccessor;
            _usersReceiver = usersReceiver;
            _usersSender = usersSender;
            _user = user;
            _unitOfWork = unitOfWork;
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ShipmentDto> AddShipment(ShipmentDto shipment)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var session = _httpContextAccessor.HttpContext.Session;
                UsersReceiverDto receiver = null;
                UsersSenderDto sender = null;
                //JsonSerializer.Deserialize<UsersReceiverDto>(existingData);

                receiver = JsonSerializer.Deserialize<UsersReceiverDto>(session.GetString("UserReceiverData"));

                sender = JsonSerializer.Deserialize<UsersSenderDto>(session.GetString("UserSenderData"));

                if (receiver == null || sender == null) return new ShipmentDto();

                var reciverId = Guid.NewGuid();
                var senderId = Guid.NewGuid();

                receiver.Id = reciverId;
                sender.Id = senderId;

                var userrecId = await _user.GetUserByEmailAsync(receiver.Email);
                receiver.UserId = userrecId.Id;

                var usersenId = await _user.GetCurrenUser();
                sender.UserId = usersenId;

               await _usersReceiver.Add(receiver);
               await _usersSender.Add(sender);

                shipment.SenderId = senderId;
                shipment.ReceiverId = reciverId;

                shipment.TrackingNumber = Guid.NewGuid().ToString();

                await Add(shipment);

                await _unitOfWork.CommitAsync();

                return shipment;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<ShipmentDto>> GetShipment()
        {
            Guid userId = await _user.GetCurrenUser();
            var shipmentLiset = _repository.GetList(a => a.CreatedBy == userId);

            return _mapper.Map <List<TbShipment> , List<ShipmentDto>>(shipmentLiset);

        }
    }
}
