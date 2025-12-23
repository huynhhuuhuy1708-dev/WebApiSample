using AutoMapper;
using WebApiSample.Entities;
using WebApiSample.Models;
using WebAPISample.Entities;
using WebAPISample.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAPISample.MappingProfiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CreateSampleRequest, Sample>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<UpdateSampleRequest, Sample>()
                .ForMember(dest => dest.ID, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ConvertUsing(new NullValueIgnoringConverter<UpdateSampleRequest, Sample>());

            CreateMap<CreateDepartmentRequest, Department>();
            CreateMap<UpdateDepartmentRequest, Department>()
                .ConvertUsing(new NullValueIgnoringConverter<UpdateDepartmentRequest, Department>());

            CreateMap<CreateEmployeeRequest, Employee>();
            CreateMap<UpdateEmployeeRequest, Employee>()
                .ConvertUsing(new NullValueIgnoringConverter<UpdateEmployeeRequest, Employee>());
        }
    }
}
