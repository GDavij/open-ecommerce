using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract;

public sealed class LocalTesseractAdapter : ILocalTesseractAdapter
{
    private readonly LocalTesseractOptions _options;
    private readonly AwsTextractSchemaParser _schemaParser = new();
    private readonly ILogger<LocalTesseractAdapter>? _logger;

    [ActivatorUtilitiesConstructor]
    public LocalTesseractAdapter(IServiceProvider serviceProvider)
    {
        var optionsAccessor = (IOptions<LocalTesseractOptions>?)serviceProvider.GetService(typeof(IOptions<LocalTesseractOptions>));
        _options = optionsAccessor?.Value ?? new LocalTesseractOptions();
        _logger = (ILogger<LocalTesseractAdapter>?)serviceProvider.GetService(typeof(ILogger<LocalTesseractAdapter>));
    }

    public LocalTesseractAdapter(
        LocalTesseractOptions options,
        ILogger<LocalTesseractAdapter>? logger = null)
    {
        _options = options ?? new LocalTesseractOptions();
        _logger = logger;
    }

    public LocalTesseractAdapter() : this(new LocalTesseractOptions(), null)
    {
    }

    public bool IsInstalled => _options.Enabled && File.Exists(_options.BinaryPath);

    public async Task<string?> ExtractTextFromImageBytesAsync(
        byte[] imageBytes,
        CancellationToken cancellationToken = default)
    {
        if (!IsInstalled)
        {
            _logger?.LogDebug("Local Tesseract is not installed or enabled at {Path}", _options.BinaryPath);
            return null;
        }

        var optimizedBytes = await ImageOcrOptimizer.OptimizeForOcrAsync(imageBytes, cancellationToken);
        var tempFile = Path.Combine(Path.GetTempPath(), $"danfe_ocr_{Guid.NewGuid():N}.png");

        try
        {
            await File.WriteAllBytesAsync(tempFile, optimizedBytes, cancellationToken);

            var psi = new ProcessStartInfo
            {
                FileName = _options.BinaryPath,
                Arguments = $"\"{tempFile}\" stdout -l {_options.Language} --psm 6",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            process.Start();

            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

            await process.WaitForExitAsync(cts.Token);
            var stdout = await stdoutTask;
            var stderr = await stderrTask;

            if (process.ExitCode != 0)
            {
                _logger?.LogWarning("Tesseract process exited with code {ExitCode}: {Stderr}", process.ExitCode, stderr);
            }

            return stdout;
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Failed to run local Tesseract OCR on image bytes.");
            return null;
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                try { File.Delete(tempFile); } catch { /* best effort */ }
            }
        }
    }

    public async Task<ExtractedFiscalDocument?> AnalyzeImageBytesAsync(
        byte[] imageBytes,
        CancellationToken cancellationToken = default)
    {
        var rawText = await ExtractTextFromImageBytesAsync(imageBytes, cancellationToken);
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return null;
        }

        var parsed = _schemaParser.Parse(rawText, "LocalTesseract");
        var metadata = new Dictionary<string, string>(parsed.RawMetadata)
        {
            { "Provider", "LocalTesseractEngine" },
            { "Language", _options.Language },
            { "BinaryPath", _options.BinaryPath }
        };

        return parsed with
        {
            Provider = "LocalTesseract",
            RawMetadata = metadata
        };
    }
}
