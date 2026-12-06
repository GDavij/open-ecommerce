using System;
using System.Collections.Generic;

namespace Core.Modules.Invoicing.Domain.Models;

public record MlFiscalValidationResult(
    bool IsValid,
    decimal ConsistencyScore,
    string RiskLevel,
    bool IsInterstate,
    string RecommendedCfop,
    decimal NcmClassificationScore,
    IReadOnlyList<string> DiscrepancyFlags,
    IReadOnlyList<string> Recommendations,
    DateTime EvaluatedAt);
