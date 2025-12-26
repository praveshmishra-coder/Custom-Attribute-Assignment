using CustomAttributeAssignment.Dependency.Attributes;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CustomAttributeAssignment.Dependency.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddAttributedServices(
            this IServiceCollection services,
            Assembly assembly)
        {
            var types = assembly.GetExportedTypes()
                .Where(t => t.IsClass && !t.IsAbstract);

            foreach (var implementation in types)
            {
                var serviceInterface = implementation.GetInterfaces().FirstOrDefault();
                if (serviceInterface == null) continue;

                if (implementation.IsDefined(typeof(ScopedAttribute), false))
                {
                    services.AddScoped(serviceInterface, implementation);
                }
                else
                {
                    services.AddTransient(serviceInterface, implementation);
                }
            }
        }
    }
}
