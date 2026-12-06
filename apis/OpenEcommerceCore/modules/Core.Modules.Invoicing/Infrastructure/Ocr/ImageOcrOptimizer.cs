using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Invoicing.Infrastructure.Ocr;

/// <summary>
/// High-performance document image optimizer for OCR and Vision LLM processing.
/// Applies auto-orientation, DPI/resolution bounding (2048px), grayscale conversion,
/// contrast stretching, and unsharp masking using native Linux tools.
/// </summary>
public static class ImageOcrOptimizer
{
    private const string MagickBinary = "/usr/bin/magick";

    public static async Task<byte[]> OptimizeForOcrAsync(byte[] inputBytes, CancellationToken cancellationToken = default)
    {
        if (inputBytes == null || inputBytes.Length == 0 || !File.Exists(MagickBinary))
            return inputBytes ?? [];

        var tempIn = Path.Combine(Path.GetTempPath(), $"ocr_in_{Guid.NewGuid():N}.png");
        var tempOut = Path.Combine(Path.GetTempPath(), $"ocr_opt_{Guid.NewGuid():N}.png");

        try
        {
            await File.WriteAllBytesAsync(tempIn, inputBytes, cancellationToken);

            var psi = new ProcessStartInfo
            {
                FileName = MagickBinary,
                Arguments = $"\"{tempIn}\" -auto-orient -resize 2048x2048\\> -colorspace gray -contrast-stretch 1%x1% -unsharp 0x1 \"{tempOut}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process != null)
            {
                await process.WaitForExitAsync(cancellationToken);
                if (process.ExitCode == 0 && File.Exists(tempOut))
                {
                    return await File.ReadAllBytesAsync(tempOut, cancellationToken);
                }
            }
        }
        catch
        {
            // Fallback gracefully to original bytes
        }
        finally
        {
            if (File.Exists(tempIn))
            {
                try { File.Delete(tempIn); } catch { }
            }
            if (File.Exists(tempOut))
            {
                try { File.Delete(tempOut); } catch { }
            }
        }

        return inputBytes;
    }
}
