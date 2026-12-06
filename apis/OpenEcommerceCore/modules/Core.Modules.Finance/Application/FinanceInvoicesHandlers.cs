using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Contracts.Http.Models;
using Core.Modules.Finance.Domain.Entities;
using Core.Modules.Finance.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Finance.Application;

public class RegisterVendorInvoiceCommandValidator : AbstractValidator<RegisterVendorInvoiceCommand>
{
    public RegisterVendorInvoiceCommandValidator()
    {
        RuleFor(x => x.SupplierId).NotEmpty().WithMessage("SupplierId is required.");
        RuleFor(x => x.SupplierName).NotEmpty().WithMessage("SupplierName is required.");
        RuleFor(x => x.InvoiceNumber).NotEmpty().WithMessage("InvoiceNumber is required.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
    }
}

public class PayVendorInvoiceCommandValidator : AbstractValidator<PayVendorInvoiceCommand>
{
    public PayVendorInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty().WithMessage("InvoiceId is required.");
        RuleFor(x => x.PaymentReference).NotEmpty().WithMessage("PaymentReference is required.");
    }
}

public class FinanceInvoicesHandlers :
    IRegisterVendorInvoiceCommandHandler,
    IPayVendorInvoiceCommandHandler,
    IListInvoicesQueryHandler
{
    private readonly IFinanceContext _context;

    public FinanceInvoicesHandlers(IFinanceContext context)
    {
        _context = context;
    }

    private static VendorInvoiceResponse MapInvoice(VendorInvoice inv)
    {
        return new VendorInvoiceResponse
        {
            Id = inv.Id,
            SupplierId = inv.SupplierId,
            SupplierName = inv.SupplierName,
            RestockOrderId = inv.RestockOrderId,
            InvoiceNumber = inv.InvoiceNumber,
            Amount = inv.Amount,
            IssueDate = inv.IssueDate,
            DueDate = inv.DueDate,
            Status = inv.Status.ToString(),
            PaymentDate = inv.PaymentDate,
            PaymentReference = inv.PaymentReference,
            CreatedAt = inv.CreatedAt
        };
    }

    public async Task<VendorInvoiceResponse> Handle(RegisterVendorInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = VendorInvoice.Create(
            request.SupplierId,
            request.SupplierName,
            request.RestockOrderId,
            request.InvoiceNumber,
            request.Amount,
            request.IssueDate,
            request.DueDate);

        _context.VendorInvoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);

        return MapInvoice(invoice);
    }

    public async Task<VendorInvoiceResponse> Handle(PayVendorInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => v.Id == request.InvoiceId, cancellationToken);

        if (invoice is null)
        {
            throw new VendorInvoiceNotFoundException(request.InvoiceId);
        }

        invoice.Pay(request.PaymentReference, DateTime.UtcNow);
        await _context.SaveChangesAsync(cancellationToken);

        return MapInvoice(invoice);
    }

    public async Task<List<VendorInvoiceResponse>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.VendorInvoices.AsNoTracking();
        if (request.SupplierId.HasValue)
        {
            query = query.Where(v => v.SupplierId == request.SupplierId.Value);
        }

        var invoices = await query.OrderByDescending(v => v.CreatedAt).ToListAsync(cancellationToken);
        return invoices.Select(MapInvoice).ToList();
    }
}
