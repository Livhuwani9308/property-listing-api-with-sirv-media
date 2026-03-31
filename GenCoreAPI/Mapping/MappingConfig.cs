using AutoMapper;
using GenCoreAPI.Entities;
using GenCoreAPI.Entities.DTOs;

namespace GenCoreAPI.Mapping
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<UserDto, User>().ReverseMap();
            });
            return mappingConfig;
        }
    }
}
