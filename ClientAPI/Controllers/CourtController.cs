using Core.DTOs.Court;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClientAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourtController : ControllerBase
    {
        private readonly ICourtService courtService;

        public CourtController(ICourtService courtService)
        {
            this.courtService = courtService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourtAsync(CreateCourtDTO createCourtDTO)
        {
            try
            {
                var createdCourt = await courtService.CreateCourtAsync(createCourtDTO);
                return CreatedAtAction(nameof(CreateCourtAsync), new { id = createdCourt.Id }, createdCourt);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

}
