using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Room;
using NhaTroTot.Core.Enums;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IRoomService
{
    Task<Result<PagedResult<RoomResponseDto>>> GetAllAsync(RoomFilterDto filter);
    Task<Result<PagedResult<RoomResponseDto>>> GetAllByLandlordAsync(int landlordId, RoomFilterDto filter);
    Task<Result<RoomResponseDto>> GetByIdAsync(int id);
    Task<Result<RoomResponseDto>> CreateAsync(CreateRoomDto dto, int landlordId);
    Task<Result<RoomResponseDto>> UpdateAsync(int id, UpdateRoomDto dto, int landlordId);
    Task<Result> UpdateStatusAsync(int id, RoomStatus status, int landlordId);
    Task<Result> DeleteAsync(int id, int landlordId);
}
