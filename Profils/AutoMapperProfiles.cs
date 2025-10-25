using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using wawapi.Models;
using wawapi.ViewModels;

namespace wawapi.Profils
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<UserForRegister, User>();
           
            CreateMap<User, UserDetailResponse>();
           
        }
    }
}