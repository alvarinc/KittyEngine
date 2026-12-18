using KittyEngine.Application.Server.Behaviors.Compositions;
using KittyEngine.Contracts.Composition;
using KittyEngine.Contracts.Services.IoC;
using KittyEngine.Infrastructure.Server.Behaviors.Compositions;
using KittyEngine.Infrastructure.Services.IoC;

namespace KittyEngine.Infrastructure.Server
{
    public sealed class ServerApplicationBuilder
    {
        public IServiceContainer Services { get; }
        public ServerApplicationOptions Options { get; }
        internal IReadOnlyList<CompositionBehavior> CompositionBehaviors
            => _compositionBehaviors;
        private List<CompositionBehavior> _compositionBehaviors = new();
        private bool _built;

        public ServerApplicationBuilder()
        {
            Options = new ServerApplicationOptions { Port = 0, Name = "Kitty Engine Server" };
            Services = ContainerBuilder.CreateContainer();
        }

        public ServerApplicationBuilder ConfigureBehaviors(Action<List<CompositionBehavior>> configure)
        {
            EnsureNotBuilt();

            ArgumentNullException.ThrowIfNull(configure);

            configure(_compositionBehaviors);

            return this;
        }

        public ServerApplicationBuilder AddKittyServerEngine()
        {
            EnsureNotBuilt();

            _compositionBehaviors = _compositionBehaviors.AddComposer<RegisterServicesBehavior>();

            return this;
        }

        public ServerApplicationBuilder AddFpsServerBehaviors()
        {
            EnsureNotBuilt();

            _compositionBehaviors = _compositionBehaviors.AddFpsServerBehaviors();

            return this;
        }

        public ServerApplication Build()
        {
            EnsureNotBuilt();

            _built = true;

            return ServerApplication.Create(this);
        }

        private void EnsureNotBuilt()
        {
            if (_built)
            {
                throw new InvalidOperationException(
                    "The ServerApplicationBuilder has already been used to build an application.");
            }
        }
    }
}
