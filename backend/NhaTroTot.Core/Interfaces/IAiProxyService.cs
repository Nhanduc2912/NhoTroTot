using NhaTroTot.Core.DTOs.Meter;
using NhaTroTot.Core.DTOs.Roommate;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IAiProxyService
{
    Task<OcrResultDto> ReadMeterAsync(Stream imageStream, string fileName);
    Task<List<MatchResultDto>> GetRoommateMatchesAsync(MatchRequestDto request);
}
