using AutoMapper;
using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Domain.Entities;


namespace HorizonFutureVest.Web.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Country, CountryDto>().ReverseMap();
            CreateMap<MacroIndicator, MacroIndicatorDto>().ReverseMap();
            CreateMap<CountryIndicator, CountryIndicatorDto>().ReverseMap();
            CreateMap<ReturnRateConfig, ReturnRateConfigDto>().ReverseMap();

        }
    }
}

