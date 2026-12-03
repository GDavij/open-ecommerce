using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Textract;
using Amazon.Textract.Model;
using Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class AwsTextractClientAdapterTests
{
    private readonly IAmazonTextract _mockClient;

    public AwsTextractClientAdapterTests()
    {
        _mockClient = Substitute.For<IAmazonTextract>();
    }

    [Fact]
    public void IsConfigured_WhenDisabled_ReturnsFalse()
    {
        // Arrange
        var options = new AwsTextractOptions { Enabled = false };
        var adapter = new AwsTextractClientAdapter(options, _mockClient);

        // Assert
        adapter.IsConfigured.ShouldBeFalse();
    }

    [Fact]
    public void IsConfigured_WhenEnabledWithClient_ReturnsTrue()
    {
        // Arrange
        var options = new AwsTextractOptions { Enabled = true };
        var adapter = new AwsTextractClientAdapter(options, _mockClient);

        // Assert
        adapter.IsConfigured.ShouldBeTrue();
    }

    [Fact]
    public async Task AnalyzeExpenseBytesAsync_WhenConfigured_CallsClientAndExtractsSummary()
    {
        // Arrange
        var options = new AwsTextractOptions { Enabled = true };
        var adapter = new AwsTextractClientAdapter(options, _mockClient);

        var fakeResponse = new AnalyzeExpenseResponse
        {
            ExpenseDocuments =
            [
                new ExpenseDocument
                {
                    ExpenseIndex = 1,
                    SummaryFields =
                    [
                        new ExpenseField
                        {
                            Type = new ExpenseType { Text = "INVOICE_RECEIPT_ID", Confidence = 99.8f },
                            ValueDetection = new ExpenseDetection { Text = "35261112345678000195550010000010421008251582", Confidence = 99.8f }
                        },
                        new ExpenseField
                        {
                            Type = new ExpenseType { Text = "VENDOR_VAT_NUMBER", Confidence = 99.0f },
                            ValueDetection = new ExpenseDetection { Text = "12.345.678/0001-95", Confidence = 99.0f }
                        },
                        new ExpenseField
                        {
                            Type = new ExpenseType { Text = "TOTAL", Confidence = 99.5f },
                            ValueDetection = new ExpenseDetection { Text = "3500.00", Confidence = 99.5f }
                        }
                    ],
                    LineItemGroups = []
                }
            ]
        };

        _mockClient.AnalyzeExpenseAsync(Arg.Any<AnalyzeExpenseRequest>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(fakeResponse));

        var fakePdfBytes = "JVBERi0xLjQK"u8.ToArray();

        // Act
        var result = await adapter.AnalyzeExpenseBytesAsync(fakePdfBytes, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.AccessKey.ShouldBe("35261112345678000195550010000010421008251582");
        result.IssuerTaxId.ShouldBe("12.345.678/0001-95");
        result.TotalAmount.ShouldBe(3500.00m);
        result.ConfidenceScore.ShouldBeGreaterThan(0.95m);
        result.Provider.ShouldBe("AwsTextract");
    }
}
