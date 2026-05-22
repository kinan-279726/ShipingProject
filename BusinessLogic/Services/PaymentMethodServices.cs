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
    public class PaymentMethodServices : BaseService<TbPaymentMethod , PaymentMethodDto> , IPaymentMethod
    {
        public PaymentMethodServices(IGenericRepository<TbPaymentMethod> repository, IMapper mapper, IUser user) : base(repository, mapper, user)
        {
        }
    }
}
