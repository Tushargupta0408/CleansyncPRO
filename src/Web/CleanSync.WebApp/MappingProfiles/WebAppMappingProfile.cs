using AutoMapper;
using WebDto = CleanSync.WebApp.Models.Dtos;
using BackendDto = CleanSync.Identity.Application.DTOs.Request;

namespace CleanSync.WebApp.MappingProfiles
{
    public class WebAppMappingProfile : Profile
    {
        public WebAppMappingProfile()
        {
            CreateMap<WebDto.CustomerRegisterDto, BackendDto.CustomerRegisterDto>();
            CreateMap<WebDto.ChangePasswordDto, BackendDto.ChangePasswordDto>();
     
        }
    }
}
