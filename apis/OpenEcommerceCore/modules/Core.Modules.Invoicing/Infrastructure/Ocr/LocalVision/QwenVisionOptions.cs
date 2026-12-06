namespace Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision;

public class QwenVisionOptions
{
    public const string SectionName = "QwenVision";

    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Base URL for the local Vision-LLM endpoint (e.g. LM Studio http://localhost:1234/v1 or Ollama http://localhost:11434).
    /// </summary>
    public string EndpointUrl { get; set; } = "http://localhost:1234/v1";

    /// <summary>
    /// Model identifier to invoke on the local VLM engine (e.g. qwen/qwen2.5-vl-7b, qwen2.5-vl, llava).
    /// </summary>
    public string ModelName { get; set; } = "qwen/qwen2.5-vl-7b";

    public int TimeoutSeconds { get; set; } = 30;
}
