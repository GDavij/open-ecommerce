using System;

namespace Core.Modules.Invoicing.Domain.Models;

public record DeclaredFiscalItem(
    Guid ProductId,
    string ProductName,
    string Ncm,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    decimal WeightKg);
