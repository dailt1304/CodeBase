using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Vivu.Application.DTOs.Responses.Users;
using Vivu.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Vivu.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.UserProfile != null ? (s.UserProfile.FullName ?? string.Empty) : string.Empty))
                .ForMember(d => d.AvatarUrl, opt => opt.MapFrom(s => s.UserProfile != null ? s.UserProfile.AvatarUrl : null))
                .ForMember(d => d.EmailConfirmed, opt => opt.MapFrom(s => s.IsEmailVerified))
                .ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => s.CreatedDate));
        }
    }
}
