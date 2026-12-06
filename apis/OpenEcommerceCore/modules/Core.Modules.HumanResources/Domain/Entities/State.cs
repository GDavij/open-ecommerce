namespace Core.Modules.HumanResources.Domain.Entities;

internal class State
{
   public Guid Id { get; init; }
   public string Name { get; init; } = default!;
   public string ShortName { get; init; } = default!;
   public List<Address> Addresses { get; init; } = default!;
}