using System;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Stock.Domain.Constants;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;

public record CreateSupplierCommandResponse
{
    public Guid Id { get; init; }
    public string Resource { get; init; } = default!;

    public static CreateSupplierCommandResponse Respond(Guid id, string resourcePath, IAppConfigService configService)
    {
        var url = configService.GetEnvironmentVariable(StockModuleUrls.AdministrativeDashboardEnvironmentVariable);
        return new CreateSupplierCommandResponse
        {
            Id = id,
            Resource = $"{url}/{resourcePath}"
        };
    }
}
