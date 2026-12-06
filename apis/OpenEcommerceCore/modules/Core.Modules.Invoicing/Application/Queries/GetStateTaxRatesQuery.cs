using System.Collections.Generic;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Queries;

public record GetStateTaxRatesQuery(int? Year = null);
