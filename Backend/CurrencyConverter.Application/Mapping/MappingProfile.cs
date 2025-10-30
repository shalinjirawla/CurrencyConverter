using AutoMapper;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ConversionHistory, ConversionHistoryDto>();
        }
    }
}
