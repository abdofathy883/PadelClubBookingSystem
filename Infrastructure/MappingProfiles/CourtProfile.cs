using AutoMapper;
using Core.DTOs.Court;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.MappingProfiles
{
    public class CourtProfile : Profile
    {
        public CourtProfile()
        {
            CreateMap<Court, CourtDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.DefaultPrice, opt => opt.MapFrom(src => src.DefaultPrice))
                .ForMember(dest => dest.CourtScedules, opt => opt.MapFrom(src => src.CourtScedules))
                .ForMember(dest => dest.CourtExceptions, opt => opt.MapFrom(src => src.CourtExceptions));
        }
    }
}
