using NhaTroTot.Core.DTOs.Meter;
using NhaTroTot.Core.DTOs.Roommate;
using NhaTroTot.Core.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace NhaTroTot.Infrastructure.Services;

public class AiProxyService : IAiProxyService
{
    private readonly HttpClient _http;

    public AiProxyService(HttpClient http) => _http = http;

    public async Task<OcrResultDto> ReadMeterAsync(Stream imageStream, string fileName)
    {
        using var content = new MultipartFormDataContent();
        using var streamContent = new StreamContent(imageStream);
        streamContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
        content.Add(streamContent, "image", fileName);

        var resp = await _http.PostAsync("/ocr/meter", content);
        if (!resp.IsSuccessStatusCode)
        {
             return new OcrResultDto(null, 0, "failed_to_reach_ai");
        }

        return await resp.Content.ReadFromJsonAsync<OcrResultDto>()
            ?? new OcrResultDto(null, 0, "failed");
    }

    public async Task<List<MatchResultDto>> GetRoommateMatchesAsync(MatchRequestDto request)
    {
        var resp = await _http.PostAsJsonAsync("/matching/roommates", request);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<List<MatchResultDto>>() ?? new List<MatchResultDto>();
    }
}
