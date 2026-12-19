using KittyEngine.Application.Client.Behaviors.Compositions;
using KittyEngine.Infrastructure.Client;
using KittyEngine.Infrastructure.Client.Behaviors.Compositions;
using KittyEngine.Rendering.Wpf.Client.Behaviors.Compositions;

namespace KittyEngine.Rendering.Wpf
{
    public static class WpfApplicationExtensions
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

        public static ClientApplicationBuilder UseWpf(this ClientApplicationBuilder builder, object placeholder, Action? onTerminate = null)
        {
            builder.UseHost(new WpfClientApplicationHost(builder.Services, placeholder, onTerminate));

            builder.ConfigureBehaviors(behaviors =>
            {
                behaviors.AddClientBehavior(new RegisterWpfServicesBehavior());
            });

            return builder;
        }
    }
}
