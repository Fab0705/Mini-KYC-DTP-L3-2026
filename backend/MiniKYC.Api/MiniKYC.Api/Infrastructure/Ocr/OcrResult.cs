namespace MiniKYC.Api.Infrastructure.Ocr;

public sealed record OcrLine(string Text, double Confidence);
public record OcrResult(IReadOnlyList<OcrLine> Lines)
{
    public double AverageConfidence => Lines.Count == 0 ? 0 : Lines.Average(line => line.Confidence);
    public string FullText => string.Join("\n", Lines.Select(line => line.Text));
}
