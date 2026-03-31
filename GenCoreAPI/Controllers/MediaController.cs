using GenCoreAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenCoreAPI.Controllers
{
    public class MediaController(IMediaService _mediaService) : BaseController
    {
        [HttpPost("property/upload/{id}")]
        public async Task<IActionResult> Upload(int id, [FromForm] IFormFileCollection files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded.");

            var response = await _mediaService.UploadMediaAsync(id, files);

            return Ok(response);
        }

        [HttpGet("property/{id}")]
        public async Task<IActionResult> GetByPropertyId(int id)
        {
            var response = await _mediaService.GetMediaByPropertyIdAsync(id);

            return Ok(response);
        }

        [HttpDelete("property/{id}/{fileName}")]
        public async Task<IActionResult> Delete(int id, string fileName)
        {
            var response = await _mediaService.DeleteMediaAsync(id, fileName);

            return response ? Ok("Deleted successfully") : StatusCode(500, "Failed to delete media");
        }

        [HttpPost("tenant/upload/{tenantId}")]
        public async Task<IActionResult> UploadTenantDocuments(int tenantId, [FromForm] IFormFileCollection files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded.");

            var result = await _mediaService.UploadTenantDocumentsAsync(tenantId, files);
            return Ok(result);
        }

        [HttpGet("tenant/{tenantId}")]
        public async Task<IActionResult> GetTenantDocuments(int tenantId)
        {
            var result = await _mediaService.GetTenantDocumentsAsync(tenantId);
            return Ok(result);
        }

        [HttpDelete("tenant/{tenantId}/{fileName}")]
        public async Task<IActionResult> DeleteTenantDocument(int tenantId, string fileName)
        {
            var result = await _mediaService.DeleteTenantDocumentAsync(tenantId, fileName);
            return result ? Ok("Deleted successfully") : StatusCode(500, "Failed to delete document");
        }
    }
}
