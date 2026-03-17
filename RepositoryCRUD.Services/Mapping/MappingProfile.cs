using AutoMapper;
using RepositoryCRUD.Domain.Entities;
using RepositoryCRUD.Services.DTOs;

namespace RepositoryCRUD.Services.Mapping;

/// <summary>
/// AutoMapper Profili - Entity ve DTO arasında veri dönüştürme
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product Entity -> ProductReadDto
        CreateMap<Product, ProductReadDto>()
            .ReverseMap();

        // ProductCreateDto -> Product Entity
        CreateMap<ProductCreateDto, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));

        // ProductUpdateDto -> Product Entity
        CreateMap<ProductUpdateDto, Product>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}
