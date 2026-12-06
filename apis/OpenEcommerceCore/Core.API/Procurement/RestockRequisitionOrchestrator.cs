using Core.API.Storefront;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RestockOrders;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.RestockOrders;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchProduct;
using Core.Modules.Stock.Application.Http.Queries.RestockOrders;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;
using Wolverine;

namespace Core.API.Procurement;

public sealed class RestockRequisitionOrchestrator
{
    private readonly IMessageBus _bus;
    private readonly ISearchRestockOrders _searchRestockOrders;
    private readonly IGetRestockOrder _getRestockOrder;
    private readonly IGetSupplierQueryHandler _getSupplier;

    public RestockRequisitionOrchestrator(
        IMessageBus bus,
        ISearchRestockOrders searchRestockOrders,
        IGetRestockOrder getRestockOrder,
        IGetSupplierQueryHandler getSupplier)
    {
        _bus = bus;
        _searchRestockOrders = searchRestockOrders;
        _getRestockOrder = getRestockOrder;
        _getSupplier = getSupplier;
    }

    public async Task<IReadOnlyList<RestockRequisitionListItem>> List(CancellationToken cancellationToken)
    {
        var page = await _searchRestockOrders.Handle(new SearchRestockOrdersQuery(1, 20), cancellationToken);

        var supplierNames = new Dictionary<Guid, string>();
        var items = new List<RestockRequisitionListItem>();
        foreach (var order in page.Page)
        {
            if (!supplierNames.TryGetValue(order.SupplierId, out var supplierName))
            {
                supplierName = await SupplierName(order.SupplierId, cancellationToken);
                supplierNames[order.SupplierId] = supplierName;
            }

            var detail = await _getRestockOrder.Handle(new GetRestockOrderQuery(order.Id), cancellationToken);
            var note = detail?.Messages.LastOrDefault()?.Content ?? string.Empty;

            items.Add(new RestockRequisitionListItem(
                order.Id,
                order.Id.ToString("N")[..8].ToUpperInvariant(),
                supplierName,
                string.Empty,
                order.TotalExpectedCost,
                order.Status.ToString(),
                order.CreatedAt,
                string.Empty,
                note,
                order.ItemCount));
        }

        return items;
    }

    public async Task<RestockRequisitionResult> Create(RestockRequisitionRequest request, CancellationToken cancellationToken)
    {
        var name = request.SupplierName?.Trim() ?? string.Empty;
        if (name.Length == 0)
            return RestockRequisitionResult.Failed("Supplier name is required.");
        if (request.TotalItems < 1)
            return RestockRequisitionResult.Failed("Quantity must be at least 1.");
        if (request.EstimatedAmount < 0)
            return RestockRequisitionResult.Failed("Estimated amount cannot be negative.");

        var products = await _bus.InvokeAsync<PaginatedList<SearchProductQueryResponse>>(
            new SearchProductQuery { Page = 1 },
            cancellationToken);
        var product = products.Page.FirstOrDefault();
        if (product is null)
            return RestockRequisitionResult.Failed("The catalog has no product to put on the restock line.");

        var (supplierId, supplierCreated) = await FindOrCreateSupplier(name, request, cancellationToken);
        var unitCost = decimal.Round(request.EstimatedAmount / request.TotalItems, 2, MidpointRounding.AwayFromZero);
        var created = await _bus.InvokeAsync<CreateRestockOrderCommandResponse>(
            new CreateRestockOrderCommand(supplierId, [new CreateRestockOrderItem(product.ProductId, request.TotalItems, unitCost)]),
            cancellationToken);

        var note = NoteFor(request.SupplierCnpj, request.Justification);
        var stored = false;
        if (note.Length > 0)
            stored = await TryStoreNote(created.Id, note, cancellationToken);

        return RestockRequisitionResult.Persisted(new RestockRequisitionListItem(
            created.Id,
            created.Id.ToString("N")[..8].ToUpperInvariant(),
            name,
            string.Empty,
            created.TotalExpectedCost,
            created.Status.ToString(),
            created.CreatedAt,
            string.Empty,
            stored ? note : string.Empty,
            request.TotalItems)
        {
            ProductName = product.Name,
            SupplierCreated = supplierCreated,
            JustificationStored = stored
        });
    }

    private async Task<(Guid Id, bool Created)> FindOrCreateSupplier(
        string name,
        RestockRequisitionRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await FindSupplier(name, cancellationToken);
        if (existing is not null)
            return (existing.Value, false);

        try
        {
            var created = await _bus.InvokeAsync<CreateSupplierCommandResponse>(new CreateSupplierCommand
            {
                Name = name,
                Email = $"restock-{Guid.NewGuid():N}@supplier.local",
                State = string.IsNullOrWhiteSpace(request.State) ? "SP" : request.State.Trim(),
                ZipCode = StorefrontCheckoutOrchestrator.ZipCodeFor(request.ZipCode),
                Neighbourhood = string.IsNullOrWhiteSpace(request.Neighbourhood) ? "Centro" : request.Neighbourhood.Trim(),
                Street = string.IsNullOrWhiteSpace(request.Street) ? "Address pending" : request.Street.Trim()
            }, cancellationToken);
            return (created.Id, true);
        }
        catch (Exception ex) when (ex.GetType().Name == "AlreadyExistentSupplierException")
        {
            existing = await FindSupplier(name, cancellationToken);
            if (existing is null)
                throw;
            return (existing.Value, false);
        }
    }

    private async Task<Guid?> FindSupplier(string name, CancellationToken cancellationToken)
    {
        var page = await _bus.InvokeAsync<PaginatedList<SearchSuppliersQueryResponse>>(
            new SearchSuppliersQuery(1, name),
            cancellationToken);
        var match = page.Page.FirstOrDefault(supplier => string.Equals(supplier.Name, name, StringComparison.OrdinalIgnoreCase));
        return match?.Id;
    }

    private async Task<string> SupplierName(Guid supplierId, CancellationToken cancellationToken)
    {
        try
        {
            var supplier = await _getSupplier.Handle(new GetSupplierQuery(supplierId), cancellationToken);
            return supplier.Name;
        }
        catch (Exception ex) when (ex.GetType().Name == "InvalidSupplierException")
        {
            return supplierId.ToString();
        }
    }

    private async Task<bool> TryStoreNote(Guid restockOrderId, string note, CancellationToken cancellationToken)
    {
        var people = await _bus.InvokeAsync<List<SearchCollaboratorsQueryResponse>>(
            new SearchCollaboratorsQuery(null, false, string.Empty),
            cancellationToken);
        var sender = people.FirstOrDefault(person => !person.Deleted);
        if (sender is null)
            return false;

        try
        {
            await _bus.InvokeAsync<SendDemandMessageCommandResponse>(
                new SendDemandMessageCommand(restockOrderId, sender.Id, "Stock", note),
                cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static string NoteFor(string? cnpj, string? justification)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(cnpj))
            parts.Add($"CNPJ {cnpj.Trim()}");
        if (!string.IsNullOrWhiteSpace(justification))
            parts.Add(justification.Trim());
        var note = string.Join(". ", parts);
        return note.Length <= 2000 ? note : note[..2000];
    }
}

public sealed record RestockRequisitionRequest(
    string SupplierName,
    string? SupplierCnpj,
    decimal EstimatedAmount,
    string? Justification,
    int TotalItems,
    string? State,
    string? ZipCode,
    string? Neighbourhood,
    string? Street);

public sealed record RestockRequisitionListItem(
    Guid Id,
    string OrderCode,
    string SupplierName,
    string SupplierCnpj,
    decimal TotalEstimatedAmount,
    string Status,
    DateTime RequestedAt,
    string RequestedBy,
    string Justification,
    int TotalItems)
{
    public string ProductName { get; init; } = string.Empty;
    public bool SupplierCreated { get; init; }
    public bool JustificationStored { get; init; }
}

public sealed record RestockRequisitionResult(bool Success, string? FailureReason, RestockRequisitionListItem? Order)
{
    public static RestockRequisitionResult Failed(string reason) => new(false, reason, null);

    public static RestockRequisitionResult Persisted(RestockRequisitionListItem order) => new(true, null, order);
}
