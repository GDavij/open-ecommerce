using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;
using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Invoicing.Application.Handlers;

public class InvoicingHandler
{
    private static long _invoiceSequence = 1000;

    public static async Task<FiscalInvoiceResponse> Handle(
        IssueFiscalInvoiceCommand command,
        IInvoicingContext context,
        IBrazilianTaxCalculationService taxService,
        INfeAccessKeyGenerator accessKeyGenerator,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var subtotal = command.Items.Sum(i => i.Quantity * i.UnitPrice);
        var taxResult = taxService.Calculate(command.OriginState, command.DestinationState, subtotal);

        var nextInvoiceNumber = Interlocked.Increment(ref _invoiceSequence);
        const int series = 1;
        var issuedAt = DateTime.UtcNow;

        var accessKey = accessKeyGenerator.GenerateAccessKey(
            command.OriginState,
            issuedAt,
            command.IssuerCnpj,
            series,
            nextInvoiceNumber);

        var taxBreakdown = new TaxBreakdown
        {
            IcmsTotal = taxResult.IcmsAmount,
            PisTotal = taxResult.PisAmount,
            CofinsTotal = taxResult.CofinsAmount,
            DifalTotal = taxResult.DifalAmount,
            EffectiveRate = taxResult.EffectiveTaxRate
        };

        var invoice = FiscalInvoice.Create(
            command.OrderId,
            series,
            nextInvoiceNumber,
            accessKey,
            command.OriginState,
            command.DestinationState,
            command.CustomerTaxId,
            command.CustomerName,
            subtotal,
            taxBreakdown);

        foreach (var itemDto in command.Items)
        {
            var item = FiscalInvoiceItem.Create(
                invoice.Id,
                itemDto.ProductId,
                itemDto.ProductName,
                itemDto.Ncm,
                itemDto.Quantity,
                itemDto.UnitPrice,
                taxResult.IcmsRate,
                taxResult.PisRate,
                taxResult.CofinsRate);

            invoice.AddItem(item);
        }

        await context.FiscalInvoices.AddAsync(invoice, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await bus.PublishAsync(FiscalInvoiceIssuedIntegrationEvent.CreateEvent(new FiscalInvoiceIssuedDto
        {
            InvoiceId = invoice.Id,
            OrderId = invoice.OrderId,
            AccessKey = invoice.AccessKey,
            TotalAmount = invoice.TotalAmount,
            TotalTaxAmount = invoice.TotalTaxAmount,
            DestinationState = invoice.DestinationState,
            IssuedAt = invoice.IssuedAt
        }));

        return FiscalInvoiceResponse.FromEntity(invoice);
    }

    public static async Task<FiscalInvoiceResponse> Handle(
        TransmitFiscalInvoiceCommand command,
        IInvoicingContext context,
        ISefazIntegrationService sefazService,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var invoice = await context.FiscalInvoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == command.InvoiceId, cancellationToken);

        if (invoice == null)
            throw new KeyNotFoundException($"Fiscal invoice with ID {command.InvoiceId} was not found.");

        var sefazResult = await sefazService.TransmitInvoiceAsync(invoice, cancellationToken);

        if (sefazResult.IsAuthorized)
        {
            invoice.Authorize(sefazResult.ProtocolNumber);
            await context.SaveChangesAsync(cancellationToken);

            await bus.PublishAsync(FiscalInvoiceAuthorizedIntegrationEvent.CreateEvent(new FiscalInvoiceAuthorizedDto
            {
                InvoiceId = invoice.Id,
                OrderId = invoice.OrderId,
                AccessKey = invoice.AccessKey,
                SefazProtocol = invoice.SefazProtocol!,
                AuthorizedAt = invoice.AuthorizedAt ?? DateTime.UtcNow
            }));
        }
        else
        {
            invoice.Reject(sefazResult.StatusMotivo);
            await context.SaveChangesAsync(cancellationToken);
        }

        return FiscalInvoiceResponse.FromEntity(invoice);
    }

    public static async Task<FiscalInvoiceResponse?> Handle(
        GetFiscalInvoiceByIdQuery query,
        IInvoicingContext context,
        CancellationToken cancellationToken)
    {
        var invoice = await context.FiscalInvoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == query.InvoiceId, cancellationToken);

        return invoice == null ? null : FiscalInvoiceResponse.FromEntity(invoice);
    }

    public static async Task<IReadOnlyList<FiscalInvoiceResponse>> Handle(
        GetFiscalInvoicesQuery query,
        IInvoicingContext context,
        CancellationToken cancellationToken)
    {
        var dbQuery = context.FiscalInvoices
            .Include(i => i.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<FiscalInvoiceStatus>(query.Status, true, out var status))
        {
            dbQuery = dbQuery.Where(i => i.Status == status);
        }

        var invoices = await dbQuery
            .OrderByDescending(i => i.IssuedAt)
            .ToListAsync(cancellationToken);

        return invoices.Select(FiscalInvoiceResponse.FromEntity).ToList();
    }
}
