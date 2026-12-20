namespace DeskFlow.Infrastructure.Tenancy;

internal sealed class TenantRow
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required string Subdomain { get; init; }
	public required bool IsActive { get; init; }
	public required DateTime CreatedAt { get; init; }
}
