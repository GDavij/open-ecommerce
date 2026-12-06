using System.Collections.Generic;

namespace Core.Modules.Invoicing.Domain.Models;

public record ShipperDeclaration(
    string ShipperTaxId,
    string CompanyName,
    string OriginState,
    string OriginCity,
    string OriginPostalCode,
    IReadOnlyList<DeclaredFiscalItem> DeclaredItems,
    decimal TotalDeclaredValue,
    decimal DeclaredGrossWeightKg,
    string DeclaredCfop);
