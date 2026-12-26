using BL_DiagramIA.Shared.DTOs;
using BL_DiagramIA.Shared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace BL_DiagramIA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagramController : ControllerBase
    {
        private readonly IDiagramService _diagramService;

        public DiagramController(IDiagramService diagramService)
        {
            _diagramService = diagramService;
        }

        [HttpPost("generate")]
        public async Task<ActionResult<DiagramResponse>> Generate([FromBody] DiagramRequest request)
        {
            var result = await _diagramService.GenerateDiagramAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
