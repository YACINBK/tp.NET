using AutoMapper;
using SchoolAPI.Models;

namespace SchoolAPI.DTOs;

public class SchoolsAutoMapperProfile : Profile
{
    public SchoolsAutoMapperProfile()
    {
        CreateMap<School, SchoolDto>();
        CreateMap<SchoolDto, School>()
            .ForMember(destination => destination.Director, option => option.MapFrom(source => string.Empty));
    }
}
