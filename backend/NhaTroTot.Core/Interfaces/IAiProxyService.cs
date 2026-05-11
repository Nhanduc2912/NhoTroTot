using NhaTroTot.Core.DTOs.Meter;
using System.IO;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IAiProxyService
{
    Task<OcrResultDto> ReadMeterAsync(Stream imageStream, string fileName);
}
