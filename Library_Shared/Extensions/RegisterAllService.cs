using Library_Shared.Base.Services;
using System.Reflection;

namespace Library_Shared.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static void RegisterAllService(this IServiceCollection services, params Assembly[] assemblies)
        {

            foreach (var assembly in assemblies)
            {
                var allTypes = assembly.GetTypes();
                var serviceTypes = allTypes
                    .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service")).ToList();

                foreach (var implType in serviceTypes)
                {
                    var interfaces = implType.GetInterfaces();
                    foreach (var iface in interfaces)
                    {
                        services.AddScoped(iface, implType);

                    }
                }
            }
        }

    }
}
