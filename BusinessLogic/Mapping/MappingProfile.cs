using AutoMapper;
using BusinessLogic.Dtos;
using Domain.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TbAboutU, AboutUsDto>().ReverseMap();

            CreateMap<TbRefreshTokens , RefreshTokensDto>().ReverseMap();

            CreateMap<TbBaseUsers, UsersDto>().ReverseMap();

            CreateMap<TbCarrier, CarrierDto>().ReverseMap();

            CreateMap<TbCity, CityDto>().ReverseMap();

            CreateMap<TbCountry, CountryDto>().ReverseMap();

            CreateMap<TbHomeSlider, HomeSliderDto>().ReverseMap();

            CreateMap<TbPaymentMethod, PaymentMethodDto>().ReverseMap();

            CreateMap<TbSetting, SettingDto>().ReverseMap();

            CreateMap<TbShipment, ShipmentDto>().ReverseMap();

            CreateMap<TbShipmentStatus, ShipmentStatusDto>().ReverseMap();

            CreateMap<TbShipmentType, ShipmentTypeDto>().ReverseMap();

            CreateMap<TbSubscriptionPackage, SubscriptionPackageDto>().ReverseMap();

            CreateMap<TbUsersReceiver, UsersReceiverDto>().ReverseMap();

            CreateMap<TbUsersSender, UsersSenderDto>().ReverseMap();

            CreateMap<TbUserSubscription, UserSubscriptionDto>().ReverseMap();

        }
    }
}
