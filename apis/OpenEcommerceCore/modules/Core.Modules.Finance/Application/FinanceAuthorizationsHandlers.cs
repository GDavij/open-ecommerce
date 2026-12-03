using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Contracts.Http.Models;
using Core.Modules.Finance.Domain.Entities;
using Core.Modules.Finance.Domain.Enums;
using Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using ScenarioControl;
using Wolverine;

namespace Core.Modules.Finance.Application;

public class ApproveRestockOrderCommandValidator : AbstractValidator<ApproveRestockOrderCommand>
{
    public ApproveRestockOrderCommandValidator()
    {
        RuleFor(x => x.RestockOrderId).NotEmpty().WithMessage("RestockOrderId is required.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
        RuleFor(x => x.BuyingManagerId).NotEmpty().WithMessage("BuyingManagerId is required.");
        RuleFor(x => x.BuyingManagerName).NotEmpty().WithMessage("BuyingManagerName is required.");
    }
}

public class DenyRestockOrderCommandValidator : AbstractValidator<DenyRestockOrderCommand>
{
    public DenyRestockOrderCommandValidator()
    {
        RuleFor(x => x.RestockOrderId).NotEmpty().WithMessage("RestockOrderId is required.");
        RuleFor(x => x.BuyingManagerId).NotEmpty().WithMessage("BuyingManagerId is required.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("Denial reason is required.");
    }
}

public class FinanceAuthorizationsHandlers :
    IApproveRestockOrderCommandHandler,
    IDenyRestockOrderCommandHandler
{
    private readonly IFinanceContext _context;
    private readonly IMessageBus _bus;
    private readonly IScenarioControl? _control;
    private readonly IHttpClientFactory? _httpFactory;
    private readonly IHttpContextAccessor? _httpContext;
    private readonly IHostEnvironment? _environment;

    public FinanceAuthorizationsHandlers(
        IFinanceContext context,
        IMessageBus bus,
        IScenarioControl? control = null,
        IHttpClientFactory? httpFactory = null,
        IHttpContextAccessor? httpContext = null,
        IHostEnvironment? environment = null)
    {
        _context = context;
        _bus = bus;
        _control = control;
        _httpFactory = httpFactory;
        _httpContext = httpContext;
        _environment = environment;
    }

    public async Task<PurchaseAuthorizationResponse> Handle(ApproveRestockOrderCommand request, CancellationToken cancellationToken)
    {
        var header = _httpContext?.HttpContext?.Request.Headers[ScenarioServices.ApprovalHeader].ToString();
        var decision = _control?.Resolve(ScenarioServices.Approval, header, _environment?.EnvironmentName);
        if (decision is { Forced: true } && _httpFactory is not null)
        {
            var answer = ScenarioDoubleClient.Post(
                _httpFactory.CreateClient(ScenarioServices.ApprovalClient),
                "/v1/decide",
                header,
                request.RestockOrderId.ToString());
            if (!answer.Approved)
                return await DenyFromDouble(request, answer.Reason ?? "Approval scenario double declined.", cancellationToken);
        }

        var now = DateTime.UtcNow;

        // Check and allocate budget for current month
        var budget = await _context.Budgets
            .FirstOrDefaultAsync(b => b.Sector == "StockProcurement" && b.Year == now.Year && b.Month == now.Month, cancellationToken);

        if (budget is null)
        {
            // Auto-provision default monthly budget of $100,000 if not initialized
            budget = Budget.Create("StockProcurement", now.Year, now.Month, 100000m);
            _context.Budgets.Add(budget);
        }

        budget.AllocateSpend(request.Amount);

        var authorization = await _context.PurchaseAuthorizations
            .FirstOrDefaultAsync(a => a.RestockOrderId == request.RestockOrderId, cancellationToken);

        if (authorization is null)
        {
            authorization = PurchaseAuthorization.Create(request.RestockOrderId, request.Amount);
            _context.PurchaseAuthorizations.Add(authorization);
        }

        authorization.Approve(request.BuyingManagerId, request.BuyingManagerName, now);
        await _context.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(new RestockOrderApprovedIntegrationEvent(
            request.RestockOrderId,
            request.Amount,
            request.BuyingManagerId,
            request.BuyingManagerName,
            now));

        return ToResponse(authorization);
    }

    private async Task<PurchaseAuthorizationResponse> DenyFromDouble(
        ApproveRestockOrderCommand request,
        string reason,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var authorization = await _context.PurchaseAuthorizations
            .FirstOrDefaultAsync(a => a.RestockOrderId == request.RestockOrderId, cancellationToken);

        if (authorization is null)
        {
            authorization = PurchaseAuthorization.Create(request.RestockOrderId, request.Amount);
            _context.PurchaseAuthorizations.Add(authorization);
        }

        authorization.Deny(request.BuyingManagerId, request.BuyingManagerName, reason, now);
        await _context.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(new RestockOrderDeniedIntegrationEvent(
            request.RestockOrderId,
            request.BuyingManagerId,
            reason,
            now));

        return ToResponse(authorization);
    }

    private static PurchaseAuthorizationResponse ToResponse(PurchaseAuthorization authorization) =>
        new()
        {
            Id = authorization.Id,
            RestockOrderId = authorization.RestockOrderId,
            Amount = authorization.Amount,
            BuyingManagerId = authorization.BuyingManagerId,
            BuyingManagerName = authorization.BuyingManagerName,
            Status = authorization.Status.ToString(),
            DenialReason = authorization.DenialReason,
            CreatedAt = authorization.CreatedAt,
            DecisionDate = authorization.DecisionDate
        };

    public async Task<PurchaseAuthorizationResponse> Handle(DenyRestockOrderCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var authorization = await _context.PurchaseAuthorizations
            .FirstOrDefaultAsync(a => a.RestockOrderId == request.RestockOrderId, cancellationToken);

        if (authorization is null)
        {
            authorization = PurchaseAuthorization.Create(request.RestockOrderId, request.Amount);
            _context.PurchaseAuthorizations.Add(authorization);
        }

        authorization.Deny(request.BuyingManagerId, request.BuyingManagerName, request.Reason, now);
        await _context.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(new RestockOrderDeniedIntegrationEvent(
            request.RestockOrderId,
            request.BuyingManagerId,
            request.Reason,
            now));

        return new PurchaseAuthorizationResponse
        {
            Id = authorization.Id,
            RestockOrderId = authorization.RestockOrderId,
            Amount = authorization.Amount,
            BuyingManagerId = authorization.BuyingManagerId,
            BuyingManagerName = authorization.BuyingManagerName,
            Status = authorization.Status.ToString(),
            DenialReason = authorization.DenialReason,
            CreatedAt = authorization.CreatedAt,
            DecisionDate = authorization.DecisionDate
        };
    }
}
