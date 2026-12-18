using KittyEngine.Contracts.Composition;

namespace KittyEngine.Application.Client.Behaviors.Compositions
{
    public static class CompositionExtensions
    {
        public static List<CompositionBehavior> AddClientBehavior(this List<CompositionBehavior> compositionBehaviors, CompositionBehavior compositionBehavior)
        {
            compositionBehaviors.Add(compositionBehavior);
            return compositionBehaviors;

        }
        public static List<CompositionBehavior> AddClientBehavior<TClientBehavior>(this List<CompositionBehavior> compositionBehaviors)
            where TClientBehavior : ClientBehavior
        {
            compositionBehaviors.Add(new ClientBehaviorComposer<TClientBehavior>());
            return compositionBehaviors;
        }

        public static List<CompositionBehavior> AddFpsClientBehaviors(this List<CompositionBehavior> compositionBehaviors)
        {
            return compositionBehaviors
                .AddClientBehavior<Application.Client.Behaviors.Inputs.ExitBehavior>()
                .AddClientBehavior<Application.Client.Behaviors.Inputs.JumpBehavior>()
                .AddClientBehavior<Application.Client.Behaviors.Inputs.MoveBehavior>()
                .AddClientBehavior<Application.Client.Behaviors.Inputs.RotateBehavior>()

                .AddClientBehavior<Application.Client.Behaviors.Commands.JoinedBehavior>()
                .AddClientBehavior<Application.Client.Behaviors.Commands.SynchronizeBehavior>();
        }
    }
}
