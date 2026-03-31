using GenCoreAPI.Entities;

namespace GenCoreAPI.Services.Interfaces
{
    public interface IPropertyService
    {
        Task<ApiResponse<List<Property>>> GetAllPropertiesAsync();
        Task<ApiResponse<Property>> GetPropertyByIdAsync(int id);
        Task<ApiResponse<Property>> CreateAsync(Property property);
        Task<ApiResponse<Property>> UpdateAsync(int id, Property property);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
