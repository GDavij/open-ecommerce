namespace Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract;

public class LocalTesseractOptions
{
    public const string SectionName = "LocalTesseract";

    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Path to the local tesseract executable (e.g. /usr/bin/tesseract).
    /// </summary>
    public string BinaryPath { get; set; } = "/usr/bin/tesseract";

    /// <summary>
    /// Tesseract language code (e.g. "eng", "por", or "por+eng").
    /// </summary>
    public string Language { get; set; } = "eng";

    public int TimeoutSeconds { get; set; } = 15;
}
