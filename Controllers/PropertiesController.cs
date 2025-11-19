using Microsoft.AspNetCore.Mvc;
using PropertyAPI.DTOs;
using PropertyAPI.Services;

namespace PropertyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertiesController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponse<PropertyDetailResponse>>> GetProperties(
            [FromQuery] PropertyFilterRequest filter)
        {
            try
            {
                var result = await _propertyService.GetPropertiesAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyDetailResponse>> GetProperty(string id)
        {
            try
            {
                var property = await _propertyService.GetPropertyDetailAsync(id);
                if (property == null)
                    return NotFound(new { message = "Propiedad no encontrada" });

                return Ok(property);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}