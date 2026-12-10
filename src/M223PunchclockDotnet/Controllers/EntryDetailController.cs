using M223PunchclockDotnet.Dto;
using M223PunchclockDotnet.Service;
using Microsoft.AspNetCore.Mvc;

namespace M223PunchclockDotnet.Controllers
{
    [ApiController]
    [Route("entry-details")]
    public class EntryDetailController : ControllerBase
    {
        private readonly EntryService _entryService;

        public EntryDetailController(EntryService entryService)
        {
            _entryService = entryService;
        }

        [HttpGet]
        [ProducesResponseType<List<EntryDetailDto>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<EntryDetailDto>>> GetAllEntryDetails()
        {
            var entries = await _entryService.FindAllWithDetails();
            return Ok(entries.Select(EntryDetailDto.FromEntity).ToList());
        }

        [HttpGet("{id}")]
        [ProducesResponseType<EntryDetailDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntryDetailDto>> GetEntryDetailById(int id)
        {
            var entry = await _entryService.FindByIdWithDetails(id);
            if (entry == null)
            {
                return NotFound();
            }

            return Ok(EntryDetailDto.FromEntity(entry));
        }
    }
}
