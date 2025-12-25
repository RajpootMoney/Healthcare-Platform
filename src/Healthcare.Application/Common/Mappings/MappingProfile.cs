using AutoMapper;

namespace Healthcare.Application.Common.Mappings;

/// <summary>
/// Base mapping profile for AutoMapper.
/// 
/// SOLID Principles:
/// - Single Responsibility: Handles object mapping configuration
/// 
/// AutoMapper is used to map between Domain entities and DTOs,
/// following the separation of concerns principle.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapping configurations will be added by derived profiles
        ApplyMappingsFromAssembly(typeof(MappingProfile).Assembly);
    }

    private void ApplyMappingsFromAssembly(System.Reflection.Assembly assembly)
    {
        var types = assembly.GetExportedTypes()
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapFrom<>)))
            .ToList();

        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);
            var methodInfo = type.GetMethod("Mapping") ??
                           type.GetInterface("IMapFrom`1")?.GetMethod("Mapping");
            methodInfo?.Invoke(instance, new object[] { this });
        }
    }
}

/// <summary>
/// Interface for types that can map from a source type.
/// </summary>
public interface IMapFrom<T>
{
    void Mapping(Profile profile) => profile.CreateMap(typeof(T), GetType());
}

