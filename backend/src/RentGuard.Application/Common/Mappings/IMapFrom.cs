using AutoMapper;

namespace RentGuard.Application.Common.Mappings;

/// <summary>
/// Marker interface for AutoMapper profile self-registration.
/// Implement on DTOs to auto-configure mapping from TSource.
/// </summary>
public interface IMapFrom<T>
{
    void Mapping(Profile profile) => profile.CreateMap(typeof(T), GetType());
}
