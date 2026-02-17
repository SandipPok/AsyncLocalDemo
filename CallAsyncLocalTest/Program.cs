using AsyncLocalTest.Implementation;
using AsyncLocalTest.Interface;
using CallAsyncLocalTest;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

class Program
{
    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices(service =>
            {
                service.AddScoped<IGraphIdentityAccessor, GraphIdentityAccessor>();
                service.AddScoped<IGraphIdentityInfoFactory, GraphIdentityInfoFactory>();
                service.AddScoped<ITestService, TestService>();
                service.AddScoped<Function>();
            })
            .Build();

        var scope = host.Services.CreateScope();
        var myService = scope.ServiceProvider.GetRequiredService<Function>();

        await myService.RunAsync();
    }
}