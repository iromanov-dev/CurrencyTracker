using AutoMapper;
using Database.Entities;
using Finance.Application.Cqrs.GetRates;
using Finance.Domain.Currencies;

namespace Finance.Application.Mapping;

public sealed class CurrencyProfile : Profile
{
    public CurrencyProfile()
    {
        CreateMap<CurrencyEntity, CurrencyRateDto>();
        CreateMap<CurrencyRateDto, CurrencyRateView>();
    }
}
