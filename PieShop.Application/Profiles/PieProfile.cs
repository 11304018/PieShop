using AutoMapper;
using PieShop.Application.Models;
using PieShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PieShop.Application.Profiles
{
    public class PieProfile : Profile
    {
        public PieProfile()
        {
            CreateMap<Pie, PieDto>()
                .ForMember(dest => dest.PieName, (options) => options.MapFrom(source => source.Name))
                .ReverseMap();
        }
    }
}
