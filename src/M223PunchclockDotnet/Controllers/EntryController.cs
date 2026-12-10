using System.Net.Mime;
using M223PunchclockDotnet.Model;
using M223PunchclockDotnet.Service;
using Microsoft.AspNetCore.Mvc;
using M223PunchclockDotnet.Dto;


namespace M223PunchclockDotnet.Controllers
{
    [ApiController]
    [Route("entries")]
    public class EntryController : ControllerBase
    {
        private readonly EntryService _entryService;

        public EntryController(EntryService entryService)
        {
            _entryService = entryService;
        }

        [HttpGet]
        [ProducesResponseType<List<EntryResponseDto>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<EntryResponseDto>>> Get()
        {
            var allEntries = await _entryService.FindAll();
            return Ok(allEntries.Select(EntryResponseDto.FromEntity).ToList());
        }

        [HttpPost()]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<EntryResponseDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EntryResponseDto>> AddEntry(EntryRequestDto dto)
        {
            var saved = await _entryService.AddEntry(ToEntity(dto));

            var response = EntryResponseDto.FromEntity(saved);
            return CreatedAtAction(nameof(Get), new { id = saved.Id }, response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType<EntryResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntryResponseDto>> DeleteEntry(int id)
        {
            var entry = (await _entryService.FindAll()).FirstOrDefault(e => e.Id == id);
            if (entry == null)
            {
                return NotFound();
            }

            var deleteEntry = await _entryService.DeleteEntry(entry);
            return Ok(EntryResponseDto.FromEntity(deleteEntry));
        }

        [HttpPut("{id}")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<EntryResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntryResponseDto>> UpdateEntry(int id, EntryRequestDto dto)
        {
            var entry = await _entryService.UpdateEntry(id, ToEntity(dto));
            if (entry == null)
            {
                return NotFound();
            }

            return Ok(EntryResponseDto.FromEntity(entry));
        }

        // Only called after model validation, so CheckIn/CheckOut are guaranteed to be set
        private static Entry ToEntity(EntryRequestDto dto)
        {
            return new Entry
            {
                CheckIn = dto.CheckIn!.Value,
                CheckOut = dto.CheckOut!.Value
            };
        }
    }
}
