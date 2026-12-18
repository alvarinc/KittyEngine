using KittyEngine.Contracts.Composition;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Infrastructure.Services.IoC;

namespace KittyEngine.Infrastructure.Client
{
    public class ClientApplicationBuilder
    {
        public IServiceContainer Services { get; }
        public ClientApplicationOptions Options { get; }

        internal IReadOnlyList<CompositionBehavior> CompositionBehaviors => _compositionBehaviors;

        internal IClientApplicationHost? Host => _host;
        private List<CompositionBehavior> _compositionBehaviors = new();
        private IClientApplicationHost? _host;
        private bool _built;

        public ClientApplicationBuilder()
        {
            Options = new ClientApplicationOptions();
            Services = ContainerBuilder.CreateContainer();
        }

        public ClientApplicationBuilder ConfigureBehaviors(Action<List<CompositionBehavior>> configure)
        {
            EnsureNotBuilt();

            ArgumentNullException.ThrowIfNull(configure);

            configure(_compositionBehaviors);

            return this;
        }

        public ClientApplicationBuilder UseHost(IClientApplicationHost host)
        {
            EnsureNotBuilt();
            ArgumentNullException.ThrowIfNull(host);
            _host = host;
            return this;
        }

        public ClientApplication Build()
        {
            EnsureNotBuilt();

            _built = true;

            return ClientApplication.Create(this);
        }

        private void EnsureNotBuilt()
        {
            if (_built)
            {
                throw new InvalidOperationException(
                    "The ClientApplicationBuilder has already been used to build an application.");
            }
        }
    }
}
