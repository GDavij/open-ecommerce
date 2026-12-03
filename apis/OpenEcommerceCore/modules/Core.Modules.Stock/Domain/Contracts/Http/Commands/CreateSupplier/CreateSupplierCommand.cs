namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;

public record CreateSupplierCommand
{
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }
    public string State { get; init; } = default!;
    public int ZipCode { get; init; }
    public string Neighbourhood { get; init; } = default!;
    public string Street { get; init; } = default!;
}
