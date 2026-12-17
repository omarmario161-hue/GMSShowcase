using AutoMapper;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<Member, MemberDetailViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("d/M/yyyy")));

            CreateMap<Session, SessionViewModel>();

            CreateMap<HealthRecord, HealthRecordViewModel>(); //CreateMap<HealthRecord, HealthRecordViewModel>();


            //In The Project Most Mappings Is Not Applied Via The Mapper Do It Later And Check Notes and Maybe rewatch the session AutoMapper again!!!
        }
    }
}
