using KittyEngine.Application.Services.IoC;
using KittyEngine.Infrastructure.Services.IoC;

namespace KittyEngine.Core
{
    /// <summary>
    /// Core container factory configuration.
    /// Host/runtime bootstrapping is owned by adapter/host projects.
    /// </summary>
    public static class Engine
    {
        private static Func<IServiceContainer> _containerBuilder = () => new DependencyInjectionServiceContainer();

        /// <summary>
        /// Use a custom build logic for Dependencies Injection containers
        /// </summary>
        /// <param name="containerBuilder">Custom build logic for Dependencies Injection containers</param>
        public static void SetContainerBuilder(Func<IServiceContainer> containerBuilder)
        {
            _containerBuilder = containerBuilder;
        }

        /// <summary>
        /// Create a Dependencies Injection container
        /// </summary>
        /// <returns>Created container</returns>
        public static IServiceContainer CreateContainer()
        {
            return _containerBuilder();
        }
    }
}
