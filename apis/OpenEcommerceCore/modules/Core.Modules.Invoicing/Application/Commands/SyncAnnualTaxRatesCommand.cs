using System.Collections.Generic;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Commands;

public record SyncAnnualTaxRatesCommand(int Year);
