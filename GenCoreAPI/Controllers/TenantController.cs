using GenCoreAPI.Entities;
using GenCoreAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenCoreAPI.Controllers
{
    public class TenantController(ITenantService _tenantService) : BaseController
    {
        [HttpGet("list")]
        public async Task<ActionResult> GetAllTenantsAsync()
        {
            var response = await _tenantService.GetAllTenantsAsync();

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("get/{id}")]
        public async Task<ActionResult> GetTenantByIdAsync(int id)
        {
            var response = await _tenantService.GetTenantByIdAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("create")]
        public async Task<ActionResult> CreateAsync([FromBody] Tenant tenant)
        {
            var response = await _tenantService.CreateAsync(tenant);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] Tenant tenant)
        {
            var response = await _tenantService.UpdateAsync(id, tenant);

            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var response = await _tenantService.DeleteAsync(id);

            return StatusCode(response.StatusCode, response);
        }

        // =============== Emergency Contacts ===============

        [HttpGet("contacts/{tenantId}")]
        public async Task<ActionResult> GetEmergencyContactsAsync(int tenantId)
        {
            var response = await _tenantService.GetEmergencyContactsAsync(tenantId);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("contacts/add")]
        public async Task<ActionResult> AddEmergencyContactAsync([FromBody] List<EmergencyContact> contact)
        {
            var response = await _tenantService.AddEmergencyContactAsync(contact);

            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("contacts/delete/{id}")]
        public async Task<ActionResult> DeleteEmergencyContactAsync(int id)
        {
            var response = await _tenantService.DeleteEmergencyContactAsync(id);

            return StatusCode(response.StatusCode, response);
        }
    }
}
