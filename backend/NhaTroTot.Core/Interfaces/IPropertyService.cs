using NhaTroTot.Core.Common;
using NhaTroTot.Core.DTOs.Property;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NhaTroTot.Core.Interfaces;

public interface IPropertyService
{
    Task<Result<List<PropertyResponseDto>>> GetAllByLandlordAsync(int landlordId);
    Task<Result<PropertyResponseDto>> GetByIdAsync(int id, int landlordId);
    Task<Result<PropertyResponseDto>> CreateAsync(CreatePropertyDto dto, int landlordId);
    Task<Result<PropertyResponseDto>> UpdateAsync(int id, UpdatePropertyDto dto, int landlordId);
    Task<Result> DeleteAsync(int id, int landlordId);
}
