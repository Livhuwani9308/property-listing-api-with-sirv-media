using GenCoreAPI.Entities;

namespace GenCoreAPI.Services.Interfaces
{
    public interface IMediaService
    {
        // -------------------- Property Images --------------------
        Task<List<PropertyImage>> UploadMediaAsync(int id, IFormFileCollection files);
        Task<List<PropertyImage>> GetMediaByPropertyIdAsync(int id);
        Task<bool> DeleteMediaAsync(int id, string fileName);

        // -------------------- Tenant Documents --------------------
        Task<List<TenantDocument>> UploadTenantDocumentsAsync(int tenantId, IFormFileCollection files);
        Task<List<TenantDocument>> GetTenantDocumentsAsync(int tenantId);
        Task<bool> DeleteTenantDocumentAsync(int tenantId, string fileName);
    }
}
