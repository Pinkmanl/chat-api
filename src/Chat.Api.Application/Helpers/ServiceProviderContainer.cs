namespace Chat.Api.Application.Helpers;

public class ServiceProviderContainer
{
    public static IServiceProvider Current { get; private set; }

    public static void SetProvider(IServiceProvider provider)
    {
        Current = provider;
    }
}
