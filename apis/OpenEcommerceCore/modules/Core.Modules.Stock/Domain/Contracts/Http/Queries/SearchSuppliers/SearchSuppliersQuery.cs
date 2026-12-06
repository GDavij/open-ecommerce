namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;

public record SearchSuppliersQuery(int Page = 1, string SearchTerm = "");
