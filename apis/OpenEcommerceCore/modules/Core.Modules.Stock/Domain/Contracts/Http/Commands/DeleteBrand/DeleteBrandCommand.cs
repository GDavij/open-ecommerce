
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteBrand;

public record DeleteBrandCommand 
{
    public Guid Id { get; init; }
}