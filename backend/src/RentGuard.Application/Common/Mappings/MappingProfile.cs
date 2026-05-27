using System.Reflection;
using AutoMapper;

namespace RentGuard.Application.Common.Mappings;

/// <summary>
/// AutoMapper profile that auto-discovers all IMapFrom implementations.
/// Scans the Application assembly for mapping configurations.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ApplyMappingsFromAssembly(Assembly.GetExecutingAssembly());
    }

    private void ApplyMappingsFromAssembly(Assembly assembly)
    {
        var mapFromType = typeof(IMapFrom<>);

        var mappingMethodName = nameof(IMapFrom<object>.Mapping);

        bool HasInterface(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == mapFromType;

        var types = assembly.GetExportedTypes()
            .Where(t => t.GetInterfaces().Any(HasInterface))
            .ToList();

        var argumentTypes = new[] { typeof(Profile) };

        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);
            var methodInfo = type.GetMethod(mappingMethodName);

            if (methodInfo is not null)
            {
                methodInfo.Invoke(instance, [this]);
            }
            else
            {
                var interfaces = type.GetInterfaces().Where(HasInterface);

                foreach (var iface in interfaces)
                {
                    var interfaceMethodInfo = iface.GetMethod(mappingMethodName, argumentTypes);
                    interfaceMethodInfo?.Invoke(instance, [this]);
                }
            }
        }
    }
}
