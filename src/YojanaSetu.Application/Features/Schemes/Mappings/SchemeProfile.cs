using AutoMapper;
using YojanaSetu.Application.Features.Schemes.Dtos;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Features.Schemes.Mappings;

public sealed class SchemeProfile : Profile
{
    public SchemeProfile()
    {
        CreateMap<Scheme, SchemeDto>()
            .ForMember(dest => dest.LastSyncedAt,
                opt => opt.MapFrom(src => src.LastSyncedAt == default ? src.CreatedAt : src.LastSyncedAt));
    }
}
