using GenCoreAPI.Entities;

namespace GenCoreAPI.Services.Interfaces
{
    public interface ITenantService
    {
        Task<ApiResponse<List<Tenant>>> GetAllTenantsAsync();
        Task<ApiResponse<Tenant>> GetTenantByIdAsync(int id);
        Task<ApiResponse<Tenant>> CreateAsync(Tenant tenant);
        Task<ApiResponse<Tenant>> UpdateAsync(int id, Tenant tenant);
        Task<ApiResponse<bool>> DeleteAsync(int id);

        // Emergency contacts
        Task<ApiResponse<List<EmergencyContact>>> GetEmergencyContactsAsync(int tenantId);
        Task<ApiResponse<List<EmergencyContact>>> AddEmergencyContactAsync(List<EmergencyContact> contact);
        Task<ApiResponse<bool>> DeleteEmergencyContactAsync(int id);
    }
}
