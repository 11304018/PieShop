using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PieShop.Application.Models;
using PieShop.Application.Services;
using PieShop.Domain.Entities;

namespace PieShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PiesController : ControllerBase
    {
        private readonly IPieService _service;

        public PiesController(IPieService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PieDto>>> GetPiesAsync()
        {
            var pies = await _service.GetPiesAsync();
            return Ok(pies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<PieDto>>> GetPieAsync(Guid id)
        {
            var pie = await _service.GetPieAsync(id);
            return Ok(pie);
        }

        [HttpPost]
        public async Task<ActionResult<PieDto>> AddPieAsync(PieDto pieDto)
        {
            PieDto dto = await _service.AddPieAsync(pieDto);
            return Ok(dto);
        }
    }
}
