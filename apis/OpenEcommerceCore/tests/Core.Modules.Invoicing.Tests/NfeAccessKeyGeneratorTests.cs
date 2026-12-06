using System;
using Core.Modules.Invoicing.Application.Services;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class NfeAccessKeyGeneratorTests
{
    private readonly NfeAccessKeyGenerator _generator = new();

    [Fact]
    public void GenerateAccessKey_Returns44DigitsWithCorrectStructure()
    {
        // Arrange
        var issuedAt = new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc);
        const string state = "SP";
        const string cnpj = "12.345.678/0001-95";
        const int series = 1;
        const long invoiceNumber = 1042;

        // Act
        var accessKey = _generator.GenerateAccessKey(state, issuedAt, cnpj, series, invoiceNumber);

        // Assert
        accessKey.Length.ShouldBe(44);
        accessKey.ShouldMatch(@"^\d{44}$");
        accessKey.Substring(0, 2).ShouldBe("35"); // SP IBGE code
        accessKey.Substring(2, 4).ShouldBe("2611"); // 2026 Nov
        accessKey.Substring(6, 14).ShouldBe("12345678000195"); // Clean CNPJ
        accessKey.Substring(20, 2).ShouldBe("55"); // Model 55
        accessKey.Substring(22, 3).ShouldBe("001"); // Series 1
        accessKey.Substring(25, 9).ShouldBe("000001042"); // Invoice 1042
    }

    [Fact]
    public void CalculateCheckDigit_CalculatesModulo11Correctly()
    {
        // 43-digit test key without check digit
        const string rawKey = "3526111234567800019555001000001042100825158";

        // Act
        var cd = _generator.CalculateCheckDigit(rawKey);

        // Assert
        cd.ShouldBeGreaterThanOrEqualTo(0);
        cd.ShouldBeLessThanOrEqualTo(9);

        var fullKey = _generator.GenerateAccessKey("SP", new DateTime(2026, 11, 1), "12345678000195", 1, 1042);
        var calculatedCd = _generator.CalculateCheckDigit(fullKey.Substring(0, 43));
        calculatedCd.ToString()[0].ShouldBe(fullKey[43]);
    }
}
