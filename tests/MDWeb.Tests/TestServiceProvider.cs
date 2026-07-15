using MDWeb.Application;
using MDWeb.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Tests;

internal static class TestServiceProvider
{
    public static ServiceProvider Create(string themeDirectory)
    {
        var services = new ServiceCollection();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddMDWebApplication();
        services.AddMDWebInfrastructure(themeDirectory);
        return services.BuildServiceProvider();
    }
}
