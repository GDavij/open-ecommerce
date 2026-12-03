using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Shared.Messaging.Commands.Invoicing;
using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;
using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Invoicing.Application.Handlers;

public class FiscalAuditHandler
{
    public static async Task<FiscalAuditResponse> Handle(
        AuditFiscalDocumentCommand command,
        IInvoicingContext context,
        IFiscalDocumentIntelligenceService docAiService,
        IFiscalDomainService fiscalDomainService,
        INfeAccessKeyGenerator accessKeyGenerator,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var invoice = await context.FiscalInvoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == command.FiscalInvoiceId, cancellationToken);

        if (invoice == null)
            throw new KeyNotFoundException($"Fiscal invoice with ID {command.FiscalInvoiceId} was not found.");

        var documentContent = !string.IsNullOrWhiteSpace(command.DocumentContent)
            ? command.DocumentContent
            : $"{{\"accessKey\":\"{invoice.AccessKey}\",\"issuerTaxId\":\"12345678000195\",\"recipientTaxId\":\"{invoice.CustomerTaxId}\",\"totalAmount\":{invoice.TotalAmount},\"icmsAmount\":{invoice.TaxBreakdown.IcmsTotal},\"pisAmount\":{invoice.TaxBreakdown.PisTotal},\"cofinsAmount\":{invoice.TaxBreakdown.CofinsTotal},\"confidence\":0.992}}";

        var extracted = await docAiService.AnalyzeDocumentAsync(documentContent, command.ProviderName, cancellationToken);

        // Execute comprehensive domain business rules validation
        var domainValidation = fiscalDomainService.ValidateDocument(extracted, invoice);

        var status = domainValidation.Status;
        var isReconciled = domainValidation.IsValid;
        var discrepancyNotes = domainValidation.SummaryNotes;

        var audit = FiscalAudit.Create(
            invoice.Id,
            extracted.Provider,
            extracted.DocumentType,
            extracted.AccessKey,
            extracted.TotalAmount,
            extracted.TotalTaxAmount,
            extracted.IcmsAmount,
            extracted.PisAmount,
            extracted.CofinsAmount,
            extracted.ConfidenceScore,
            status,
            discrepancyNotes,
            isReconciled);

        await context.FiscalAudits.AddAsync(audit, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await bus.PublishAsync(FiscalDocumentAuditedIntegrationEvent.CreateEvent(new FiscalDocumentAuditedDto
        {
            AuditId = audit.Id,
            FiscalInvoiceId = invoice.Id,
            AccessKey = audit.AccessKeyExtracted,
            TotalAmountExtracted = audit.TotalAmountExtracted,
            TotalTaxExtracted = audit.TotalTaxExtracted,
            ConfidenceScore = audit.ConfidenceScore,
            Status = audit.Status.ToString(),
            Provider = audit.ProviderName,
            IsReconciled = audit.IsReconciled,
            DiscrepancyNotes = audit.DiscrepancyNotes,
            AuditedAt = audit.AuditedAt
        }));

        return FiscalAuditResponse.FromEntity(audit);
    }

    public static async Task<StandaloneDocumentAnalysisResponse> Handle(
        AnalyzeFiscalDocumentCommand command,
        IFiscalDocumentIntelligenceService docAiService,
        IFiscalDomainService fiscalDomainService,
        INfeAccessKeyGenerator accessKeyGenerator,
        CancellationToken cancellationToken)
    {
        var extracted = await docAiService.AnalyzeDocumentAsync(command.DocumentContent, command.ProviderName, cancellationToken);

        var domainValidation = fiscalDomainService.ValidateDocument(extracted);

        return new StandaloneDocumentAnalysisResponse(
            extracted.AccessKey,
            extracted.IssuerTaxId,
            extracted.RecipientTaxId,
            extracted.TotalAmount,
            extracted.IcmsAmount,
            extracted.PisAmount,
            extracted.CofinsAmount,
            extracted.TotalTaxAmount,
            extracted.ConfidenceScore,
            extracted.DocumentType,
            extracted.Provider,
            domainValidation.IsValid,
            domainValidation.SummaryNotes);
    }

    public static async Task<AnalyzeFiscalDocumentIntegrationResponse> Handle(
        AnalyzeFiscalDocumentIntegrationCommand command,
        IFiscalDocumentIntelligenceService docAiService,
        IFiscalDomainService fiscalDomainService,
        CancellationToken cancellationToken)
    {
        var extracted = await docAiService.AnalyzeDocumentAsync(command.DocumentContent, command.ProviderName, cancellationToken);
        var domainValidation = fiscalDomainService.ValidateDocument(extracted);

        return new AnalyzeFiscalDocumentIntegrationResponse(
            extracted.AccessKey,
            extracted.IssuerTaxId,
            extracted.RecipientTaxId,
            extracted.TotalAmount,
            extracted.IcmsAmount,
            extracted.PisAmount,
            extracted.CofinsAmount,
            extracted.TotalTaxAmount,
            extracted.ConfidenceScore,
            extracted.DocumentType,
            extracted.Provider,
            domainValidation.IsValid,
            domainValidation.SummaryNotes);
    }

    public static async Task<IReadOnlyList<FiscalAuditResponse>> Handle(
        GetFiscalInvoiceAuditsQuery query,
        IInvoicingContext context,
        CancellationToken cancellationToken)
    {
        var audits = await context.FiscalAudits
            .Where(a => a.FiscalInvoiceId == query.FiscalInvoiceId)
            .OrderByDescending(a => a.AuditedAt)
            .ToListAsync(cancellationToken);

        return audits.Select(FiscalAuditResponse.FromEntity).ToList();
    }
}
