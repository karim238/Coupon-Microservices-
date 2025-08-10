using AutoMapper;
using Mango.Services.CouponApi.Models;
using Mango.Services.CouponApi.Models.DTO;

namespace Mango.Services.CouponApi
{
    public class MappingConfig 
    {
       public static MapperConfiguration RegisterMaps()
        {
            var mappingconfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Coupon, CouponResponseDto>();
                config.CreateMap<CouponResponseDto, Coupon>();
            });
            return mappingconfig;
        }
    }
}
