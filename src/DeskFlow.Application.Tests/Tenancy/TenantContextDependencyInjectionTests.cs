using DeskFlow.Application.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace DeskFlow.Application.Tests.Tenancy;

public sealed class TenantContextDependencyInjectionTests
{
	[Fact]
	public void TenantContext_WithinSameScope_ResolvesSameInstance()
	{
		var services = new ServiceCollection();
		services.AddApplication();

		using var provider = services.BuildServiceProvider();
		using var scope = provider.CreateScope();

		var ctx = scope.ServiceProvider.GetRequiredService<ITenantContext>();
		var ctxSetter = scope.ServiceProvider.GetRequiredService<ITenantContextSetter>();

		Assert.Same(ctx, ctxSetter);
	}

	[Fact]
	public void TenantContext_AcrossDifferentScopes_ResolvesDifferentInstances()
	{
		var services = new ServiceCollection();
		services.AddApplication();

		using var provider = services.BuildServiceProvider();
		using var scope1 = provider.CreateScope();
		using var scope2 = provider.CreateScope();

		var ctx1 = scope1.ServiceProvider.GetRequiredService<ITenantContext>();

		var ctx2 = scope2.ServiceProvider.GetRequiredService<ITenantContext>();

		Assert.NotSame(ctx1, ctx2);
	}

}
