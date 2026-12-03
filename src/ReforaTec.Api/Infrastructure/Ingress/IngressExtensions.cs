using Microsoft.AspNetCore.HttpOverrides;

namespace ReforaTec.Api.Infrastructure.Ingress;

internal static class IngressExtensions
{
    public static IServiceCollection AddIngress(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(IngressOptions.SectionName);

        services.Configure<IngressOptions>(section);
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
        services.AddSingleton<IClientIpResolver, ClientIpResolver>();

        return services;
    }
}
