using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using DataAccess.Contracts;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Services
{
    public class SubscriptionPackagesServices : BaseService<TbSubscriptionPackage , SubscriptionPackageDto>,ISubscriptionPackages
    {
        public SubscriptionPackagesServices(IGenericRepository<TbSubscriptionPackage> repository, IMapper mapper, IUser user) : base(repository, mapper, user)
        {
        }
    }
}
