using DeskFlow.Application.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace DeskFlow.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddScoped<TenantContext>();
		services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
		services.AddScoped<ITenantContextSetter>(sp => sp.GetRequiredService<TenantContext>());
		return services;
	}
}
