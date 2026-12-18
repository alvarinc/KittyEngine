
namespace KittyEngine.Infrastructure.Client
{
    public interface IClientApplicationHost
    {
        void Attach();
        void OnTerminated();
    }
}
