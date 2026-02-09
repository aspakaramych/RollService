using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using RollService.Core.Interfaces;

namespace RollService.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public Mock<IRollService> RollServiceMock { get; } = new();
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IRollService));
            if (descriptor != null) services.Remove(descriptor);
            services.AddScoped(_ => RollServiceMock.Object);
        });
    }
}