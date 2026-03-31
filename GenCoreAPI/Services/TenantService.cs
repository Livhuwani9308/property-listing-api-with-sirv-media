using GenCoreAPI.Domain;
using GenCoreAPI.Entities;
using GenCoreAPI.Services.Interfaces;
using GenCoreAPI.Utilities;
using Microsoft.EntityFrameworkCore;

namespace GenCoreAPI.Services
{
    public class TenantService(
        AppDbContext _db,
        IResponseHelper _response
        ) : ITenantService
    {
        // ========================= TENANTS ========================= //

        public async Task<ApiResponse<List<Tenant>>> GetAllTenantsAsync()
        {
            var tenants = await _db.Tenants.ToListAsync();

            return tenants.Count > 0
                ? _response.Create(true, 200, "Tenants retrieved successfully", tenants)
                : _response.Create<List<Tenant>>(false, 404, "No tenants found", null);
        }

        public async Task<ApiResponse<Tenant>> GetTenantByIdAsync(int id)
        {
            var tenant = await _db.Tenants.FindAsync(id);

            if (tenant == null)
                return _response.Create<Tenant>(false, 404, "Tenant not found", null);

            return _response.Create(true, 200, "Tenant retrieved successfully", tenant);
        }

        public async Task<ApiResponse<Tenant>> CreateAsync(Tenant tenant)
        {
            if (tenant == null)
                return _response.Create<Tenant>(false, 400, "Invalid tenant data", null);

            bool emailExists = await _db.Tenants.AnyAsync(t => t.Email == tenant.Email);
            if (emailExists)
                return _response.Create<Tenant>(false, 409, "Tenant with this email already exists", null);

            _db.Tenants.Add(tenant);
            await _db.SaveChangesAsync();

            return _response.Create(true, 201, "Tenant created successfully", tenant);
        }

        public async Task<ApiResponse<Tenant>> UpdateAsync(int id, Tenant tenant)
        {
            if (id != tenant.Id || tenant == null)
                return _response.Create<Tenant>(false, 404, "Invalid tenant data", null);

            var existing = await _db.Tenants.FindAsync(tenant.Id);

            if (existing == null)
                return _response.Create<Tenant>(false, 404, "Tenant not found", null);

            existing.IdNumber = tenant.IdNumber;
            existing.FirstName = tenant.FirstName;
            existing.LastName = tenant.LastName;
            existing.Email = tenant.Email;
            existing.Phone = tenant.Phone;
            existing.Address = tenant.Address;

            _db.Tenants.Update(existing);
            await _db.SaveChangesAsync();

            return _response.Create(true, 200, "Tenant updated successfully", existing);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var tenant = await _db.Tenants.FindAsync(id);
            if (tenant == null)
                return _response.Create(false, 404, "Tenant not found", false);

            var contacts = await _db.EmergencyContacts
                .Where(c => c.TenantId == id)
                .ToListAsync();

            _db.EmergencyContacts.RemoveRange(contacts);
            _db.Tenants.Remove(tenant);
            await _db.SaveChangesAsync();

            return _response.Create(true, 200, "Tenant deleted successfully", true);
        }

        // ========================= EMERGENCY CONTACTS ========================= //

        public async Task<ApiResponse<List<EmergencyContact>>> GetEmergencyContactsAsync(int tenantId)
        {
            bool tenantExists = await _db.Tenants.AnyAsync(t => t.Id == tenantId);
            if (!tenantExists)
                return _response.Create<List<EmergencyContact>>(false, 404, "Tenant not found", null);

            var contacts = await _db.EmergencyContacts
                .Where(c => c.TenantId == tenantId)
                .ToListAsync();

            return contacts.Count > 0
                ? _response.Create(true, 200, "Contacts retrieved successfully", contacts)
                : _response.Create<List<EmergencyContact>>(false, 404, "No emergency contacts found", null);
        }

        public async Task<ApiResponse<List<EmergencyContact>>> AddEmergencyContactAsync(List<EmergencyContact> contacts)
        {
            if (contacts == null || !contacts.Any())
                return _response.Create<List<EmergencyContact>>(false, 400, "No emergency contacts provided", null);

            // Validate tenant existence using the first contact's TenantId
            var tenantId = contacts.First().TenantId;
            var tenantExists = await _db.Tenants.AnyAsync(t => t.Id == tenantId);
            if (!tenantExists)
                return _response.Create<List<EmergencyContact>>(false, 404, "Tenant not found", null);

            // Add all contacts
            await _db.EmergencyContacts.AddRangeAsync(contacts);
            await _db.SaveChangesAsync();

            return _response.Create(true, 201, "Emergency contacts added successfully", contacts);
        }

        public async Task<ApiResponse<bool>> DeleteEmergencyContactAsync(int tenantId)
        {
            var contacts = await _db.EmergencyContacts
                .Where(c => c.TenantId == tenantId)
                .ToListAsync();

            if (!contacts.Any())
                return _response.Create(false, 404, "No emergency contacts found for this tenant", false);

            _db.EmergencyContacts.RemoveRange(contacts);
            await _db.SaveChangesAsync();

            return _response.Create(true, 200, "Emergency contacts deleted successfully", true);
        }

    }

}
