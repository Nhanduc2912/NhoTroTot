namespace NhaTroTot.Core.DTOs.Meter;

public record OcrResultDto(
    string? Reading,
    float Confidence,
    string Message
);
