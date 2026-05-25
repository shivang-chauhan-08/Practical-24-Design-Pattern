using AutoMapper;
using Employee.DAL.DTOs;

namespace Employee.DAL.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Entity.Employee, EmployeeCreateDTO>().ReverseMap();
        CreateMap<Entity.Employee, EmployeeUpdateDTO>().ReverseMap();
    }
}