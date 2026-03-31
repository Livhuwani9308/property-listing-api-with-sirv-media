using GenCoreAPI.Domain;
using GenCoreAPI.Entities;
using GenCoreAPI.Services.Interfaces;
using GenCoreAPI.Utilities;
using Microsoft.EntityFrameworkCore;

namespace GenCoreAPI.Services
{
    public class PropertyService(
    AppDbContext _db,
    IResponseHelper _response
) : IPropertyService
    {
        // ========================= PROPERTIES ========================= //

        public async Task<ApiResponse<List<Property>>> GetAllPropertiesAsync()
        {
            var properties = await _db.Properties.ToListAsync();

            return properties.Count > 0
                ? _response.Create(true, 200, "Properties retrieved successfully", properties)
                : _response.Create<List<Property>>(false, 404, "No properties found", null);
        }

        public async Task<ApiResponse<Property>> GetPropertyByIdAsync(int id)
        {
            var property = await _db.Properties.FindAsync(id);

            if (property == null)
                return _response.Create<Property>(false, 404, "Property not found", null);

            return _response.Create(true, 200, "Property retrieved successfully", property);
        }

        public async Task<ApiResponse<Property>> CreateAsync(Property property)
        {
            if (property == null)
                return _response.Create<Property>(false, 400, "Invalid property data", null);

            await _db.Properties.AddAsync(property);
            await _db.SaveChangesAsync();

            return _response.Create(true, 201, "Property created successfully", property);
        }

        public async Task<ApiResponse<Property>> UpdateAsync(int id, Property property)
        {
            if (id != property.Id || property == null)
                return _response.Create<Property>(false, 400, "Invalid property data", null);

            var existing = await _db.Properties.FindAsync(id);
            if (existing == null)
                return _response.Create<Property>(false, 404, "Property not found", null);

            // Update fields
            existing.LandlordId = property.LandlordId;
            existing.Description = property.Description;
            existing.Bedroom = property.Bedroom;
            existing.Bathroom = property.Bathroom;
            existing.HasParking = property.HasParking;
            existing.RentAmount = property.RentAmount;
            existing.DepositAmount = property.DepositAmount;
            existing.AvailableFrom = property.AvailableFrom;
            existing.IsAvailable = property.IsAvailable;
            existing.Street = property.Street;
            existing.City = property.City;
            existing.Province = property.Province;
            existing.PostalCode = property.PostalCode;
            existing.SizeInSquareMeters = property.SizeInSquareMeters;
            existing.UpdatedAt = DateTime.UtcNow;

            _db.Properties.Update(existing);
            await _db.SaveChangesAsync();

            return _response.Create(true, 200, "Property updated successfully", existing);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var property = await _db.Properties.FindAsync(id);
            if (property == null)
                return _response.Create(false, 404, "Property not found", false);

            _db.Properties.Remove(property);
            await _db.SaveChangesAsync();

            return _response.Create(true, 200, "Property deleted successfully", true);
        }
    }
}
