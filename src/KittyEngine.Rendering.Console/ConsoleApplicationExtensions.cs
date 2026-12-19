using KittyEngine.Application.Client.Behaviors.Compositions;
using KittyEngine.Infrastructure.Client;
using KittyEngine.Infrastructure.Client.Behaviors.Compositions;
using KittyEngine.Rendering.Console.Client.Behaviors.Compositions;

namespace KittyEngine.Rendering.Console
{
    public static class ConsoleApplicationExtensions
    {
        public static ClientApplicationBuilder AddKittyClientEngine(this ClientApplicationBuilder builder)
        {
            builder.ConfigureBehaviors(behaviors =>
            {
                behaviors.AddClientBehavior(new RegisterServicesBehavior());
            });

            return builder;
        }

        public static ClientApplicationBuilder AddFpsClientBehaviors(this ClientApplicationBuilder builder)
        {
            builder.ConfigureBehaviors(behaviors =>
            {
                behaviors.AddFpsClientBehaviors();
            });

            return builder;
        }

        public static ClientApplicationBuilder UseConsole(this ClientApplicationBuilder builder, Action? onTerminate = null)
        {
            builder.UseHost(new ConsoleClientApplicationHost(onTerminate));

            builder.ConfigureBehaviors(behaviors =>
            {
                behaviors.AddClientBehavior(new RegisterConsoleServicesBehavior());
            });

            return builder;
        }
    }
}
