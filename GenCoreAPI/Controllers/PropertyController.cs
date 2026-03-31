using GenCoreAPI.Entities;
using GenCoreAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenCoreAPI.Controllers
{
    public class PropertyController(IPropertyService _propertyService) : BaseController
    {
        [HttpGet("list")]
        public async Task<ActionResult> GetAllPropertiesAsync()
        {
            var response = await _propertyService.GetAllPropertiesAsync();

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("get/{id}")]
        public async Task<ActionResult> GetPropertyByIdAsync(int id)
        {
            var response = await _propertyService.GetPropertyByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("create")]
        public async Task<ActionResult> CreateAsync([FromBody] Property property)
        {
            var response = await _propertyService.CreateAsync(property);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] Property property)
        {
            var response = await _propertyService.UpdateAsync(id, property);

            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var response = await _propertyService.DeleteAsync(id);

            return StatusCode(response.StatusCode, response);
        }
    }
}
