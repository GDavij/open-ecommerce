using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Domain.Contracts.Http.Models;

namespace Core.Modules.Finance.Domain.Contracts.Http;

public record ApproveRestockOrderCommand
{
    public Guid RestockOrderId { get; init; }
    public decimal Amount { get; init; }
    public Guid BuyingManagerId { get; init; }
    public string BuyingManagerName { get; init; } = default!;
}

public interface IApproveRestockOrderCommandHandler
{
    Task<PurchaseAuthorizationResponse> Handle(ApproveRestockOrderCommand request, CancellationToken cancellationToken);
}

public record DenyRestockOrderCommand
{
    public Guid RestockOrderId { get; init; }
    public decimal Amount { get; init; }
    public Guid BuyingManagerId { get; init; }
    public string BuyingManagerName { get; init; } = default!;
    public string Reason { get; init; } = default!;
}

public interface IDenyRestockOrderCommandHandler
{
    Task<PurchaseAuthorizationResponse> Handle(DenyRestockOrderCommand request, CancellationToken cancellationToken);
}

public record RegisterVendorInvoiceCommand
{
    public Guid SupplierId { get; init; }
    public string SupplierName { get; init; } = default!;
    public Guid? RestockOrderId { get; init; }
    public string InvoiceNumber { get; init; } = default!;
    public decimal Amount { get; init; }
    public DateTime IssueDate { get; init; }
    public DateTime DueDate { get; init; }
}

public interface IRegisterVendorInvoiceCommandHandler
{
    Task<VendorInvoiceResponse> Handle(RegisterVendorInvoiceCommand request, CancellationToken cancellationToken);
}

public record PayVendorInvoiceCommand
{
    public Guid InvoiceId { get; init; }
    public string PaymentReference { get; init; } = default!;
}

public interface IPayVendorInvoiceCommandHandler
{
    Task<VendorInvoiceResponse> Handle(PayVendorInvoiceCommand request, CancellationToken cancellationToken);
}

public record GetBudgetQuery
{
    public string Sector { get; init; } = "StockProcurement";
    public int Year { get; init; }
    public int Month { get; init; }
}

public interface IGetBudgetQueryHandler
{
    Task<BudgetResponse> Handle(GetBudgetQuery request, CancellationToken cancellationToken);
}

public record ListInvoicesQuery
{
    public Guid? SupplierId { get; init; }
}

public interface IListInvoicesQueryHandler
{
    Task<List<VendorInvoiceResponse>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken);
}
