using AutoMapper;
using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dto
{
    public class myProfile : Profile
    {
        public myProfile()
        {
            CreateMap<TypeEvent, type_eventDto>();
            CreateMap<type_eventDto,TypeEvent >();
            CreateMap<User, usersDto>();
            CreateMap<usersDto, User>();
            CreateMap<Association, associationDto>();
            CreateMap<associationDto, Association>();
            //CreateMap<BusinessOwner, businessownerDto>();
            //CreateMap<businessownerDto, BusinessOwner>();
            CreateMap<Category, categoryDto>();
            CreateMap<categoryDto, Category>();
            CreateMap<SettingEvent, settingEventDto>().ForMember(dest => dest.UserMail,
              opt => opt.MapFrom(src => src.User.UserMail))
                .ForMember(dest => dest.UserLastName,
              opt => opt.MapFrom(src => src.User.UserLastName))
                .ForMember(dest => dest.UserFirstName,
              opt => opt.MapFrom(src => src.User.UserFirstName))
                 .ForMember(dest => dest.BusinessName,
              opt => opt.MapFrom(src => src.Business.BusinessName));
            CreateMap<settingEventDto, SettingEvent>();
            CreateMap<BusinessOwner, businessownerDto>().ForMember
              (dest => dest.categoryname,
              opt => opt.MapFrom(src => src.Category.CategoryName));
            CreateMap<businessownerDto, BusinessOwner>();
        }
    }
        
    }

