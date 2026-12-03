using System;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Stock.Domain.Constants;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateSupplier;

public record UpdateSupplierCommandResponse
{
    public Guid Id { get; init; }
    public string Resource { get; init; } = default!;

    public static UpdateSupplierCommandResponse Respond(Guid id, string resourcePath, IAppConfigService configService)
    {
        var url = configService.GetEnvironmentVariable(StockModuleUrls.AdministrativeDashboardEnvironmentVariable);
        return new UpdateSupplierCommandResponse
        {
            Id = id,
            Resource = $"{url}/{resourcePath}"
        };
    }
}
