using System;
using Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class AwsTextractSchemaParserTests
{
    private readonly AwsTextractSchemaParser _parser = new();

    [Fact]
    public void Parse_WhenExpenseJsonSupplied_ExtractsSummaryFieldsAndCalculatesConfidence()
    {
        // Arrange
        var expenseJson = """
        {
          "DocumentMetadata": { "Pages": 1 },
          "ExpenseDocuments": [
            {
              "ExpenseIndex": 1,
              "SummaryFields": [
                {
                  "Type": { "Text": "INVOICE_RECEIPT_ID", "Confidence": 99.8 },
                  "LabelDetection": { "Text": "CHAVE DE ACESSO", "Confidence": 99.0 },
                  "ValueDetection": { "Text": "35261112345678000195550010000010421008251582", "Confidence": 99.9 },
                  "PageNumber": 1
                },
                {
                  "Type": { "Text": "VENDOR_VAT_NUMBER", "Confidence": 99.5 },
                  "ValueDetection": { "Text": "12.345.678/0001-95", "Confidence": 99.5 },
                  "PageNumber": 1
                },
                {
                  "Type": { "Text": "RECEIVER_VAT_NUMBER", "Confidence": 98.9 },
                  "ValueDetection": { "Text": "98.765.432/0001-10", "Confidence": 98.9 },
                  "PageNumber": 1
                },
                {
                  "Type": { "Text": "TOTAL", "Confidence": 99.2 },
                  "ValueDetection": { "Text": "4998.00", "Confidence": 99.2 },
                  "PageNumber": 1
                },
                {
                  "Type": { "Text": "TAX", "Confidence": 98.0 },
                  "ValueDetection": { "Text": "1361.95", "Confidence": 98.0 },
                  "PageNumber": 1
                },
                {
                  "LabelDetection": { "Text": "VALOR ICMS", "Confidence": 97.5 },
                  "ValueDetection": { "Text": "599.76", "Confidence": 97.5 },
                  "PageNumber": 1
                },
                {
                  "LabelDetection": { "Text": "VALOR PIS", "Confidence": 97.0 },
                  "ValueDetection": { "Text": "82.47", "Confidence": 97.0 },
                  "PageNumber": 1
                },
                {
                  "LabelDetection": { "Text": "VALOR COFINS", "Confidence": 97.0 },
                  "ValueDetection": { "Text": "379.85", "Confidence": 97.0 },
                  "PageNumber": 1
                }
              ],
              "LineItemGroups": [
                {
                  "LineItemGroupIndex": 1,
                  "LineItems": [
                    {
                      "LineItemExpenseFields": [
                        {
                          "Type": { "Text": "ITEM", "Confidence": 99.0 },
                          "ValueDetection": { "Text": "Smartphone Ultra 5G 256GB", "Confidence": 99.0 }
                        },
                        {
                          "Type": { "Text": "PRICE", "Confidence": 99.5 },
                          "ValueDetection": { "Text": "4998.00", "Confidence": 99.5 }
                        }
                      ]
                    }
                  ]
                }
              ]
            }
          ]
        }
        """;

        // Act
        var result = _parser.Parse(expenseJson, "AwsTextract");

        // Assert
        result.ShouldNotBeNull();
        result.AccessKey.ShouldBe("35261112345678000195550010000010421008251582");
        result.IssuerTaxId.ShouldBe("12.345.678/0001-95");
        result.RecipientTaxId.ShouldBe("98.765.432/0001-10");
        result.TotalAmount.ShouldBe(4998.00m);
        result.TotalTaxAmount.ShouldBe(1361.95m);
        result.IcmsAmount.ShouldBe(599.76m);
        result.PisAmount.ShouldBe(82.47m);
        result.CofinsAmount.ShouldBe(379.85m);
        result.ConfidenceScore.ShouldBeGreaterThan(0.95m);
        result.RawMetadata["Parser"].ShouldBe("AwsTextractExpenseParser");
        result.RawMetadata["SummaryFieldsExtracted"].ShouldBe("8");
    }

    [Fact]
    public void Parse_WhenBlocksJsonSupplied_ExtractsLinesAndKeyValues()
    {
        // Arrange
        var blocksJson = """
        {
          "DocumentMetadata": { "Pages": 1 },
          "Blocks": [
            {
              "BlockType": "PAGE",
              "Id": "page-1",
              "Confidence": 100.0
            },
            {
              "BlockType": "LINE",
              "Id": "line-1",
              "Text": "DANFE NOTA FISCAL ELETRONICA CHAVE DE ACESSO 35261112345678000195550010000010421008251582",
              "Confidence": 99.5
            },
            {
              "BlockType": "LINE",
              "Id": "line-2",
              "Text": "EMITENTE CNPJ 12.345.678/0001-95 DESTINATARIO 98.765.432/0001-10",
              "Confidence": 98.8
            },
            {
              "BlockType": "LINE",
              "Id": "line-3",
              "Text": "VALOR TOTAL R$ 2.450,00 VALOR ICMS R$ 441,00",
              "Confidence": 99.1
            }
          ]
        }
        """;

        // Act
        var result = _parser.Parse(blocksJson, "AwsTextract");

        // Assert
        result.ShouldNotBeNull();
        result.AccessKey.ShouldBe("35261112345678000195550010000010421008251582");
        result.IssuerTaxId.ShouldBe("12.345.678/0001-95");
        result.RecipientTaxId.ShouldBe("98.765.432/0001-10");
        result.TotalAmount.ShouldBe(2450.00m);
        result.IcmsAmount.ShouldBe(441.00m);
        result.RawMetadata["Parser"].ShouldBe("AwsTextractBlockParser");
    }

    [Fact]
    public void Parse_WhenEmptyOrWhitespaceSupplied_ReturnsSafeDefaults()
    {
        // Act
        var result = _parser.Parse(string.Empty, "AwsTextract");

        // Assert
        result.ShouldNotBeNull();
        result.AccessKey.ShouldBeEmpty();
        result.TotalAmount.ShouldBe(0m);
        result.ConfidenceScore.ShouldBe(0m);
    }
}
