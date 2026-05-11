using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Meter;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IMeterService
{
    Task<Result<MeterResponseDto>> CreateAsync(CreateMeterDto dto, int landlordId);
    Task<Result<List<MeterResponseDto>>> GetByRoomAsync(int roomId, int landlordId);
}
