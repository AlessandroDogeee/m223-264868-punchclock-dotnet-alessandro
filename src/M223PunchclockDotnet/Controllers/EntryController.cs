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
        private readonly CategoryService _categoryService;
        private readonly TagService _tagService;

        public EntryController(EntryService entryService, CategoryService categoryService, TagService tagService)
        {
            _entryService = entryService;
            _categoryService = categoryService;
            _tagService = tagService;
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
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntryResponseDto>> AddEntry(EntryRequestDto dto)
        {
            if (dto.CategoryId.HasValue && await _categoryService.FindById(dto.CategoryId.Value) == null)
            {
                return Problem(detail: $"Category {dto.CategoryId} not found.", statusCode: StatusCodes.Status404NotFound);
            }

            // Unknown tag IDs are the ones that could not be loaded
            var tags = await _tagService.FindByIds(dto.TagIds);
            var missingTagIds = dto.TagIds.Except(tags.Select(tag => tag.Id)).ToList();
            if (missingTagIds.Count > 0)
            {
                return Problem(detail: $"Tags not found: {string.Join(", ", missingTagIds)}.", statusCode: StatusCodes.Status404NotFound);
            }

            var saved = await _entryService.AddEntry(ToEntity(dto, tags));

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
            if (dto.CategoryId.HasValue && await _categoryService.FindById(dto.CategoryId.Value) == null)
            {
                return Problem(detail: $"Category {dto.CategoryId} not found.", statusCode: StatusCodes.Status404NotFound);
            }

            // Unknown tag IDs are the ones that could not be loaded
            var tags = await _tagService.FindByIds(dto.TagIds);
            var missingTagIds = dto.TagIds.Except(tags.Select(tag => tag.Id)).ToList();
            if (missingTagIds.Count > 0)
            {
                return Problem(detail: $"Tags not found: {string.Join(", ", missingTagIds)}.", statusCode: StatusCodes.Status404NotFound);
            }

            var entry = await _entryService.UpdateEntry(id, ToEntity(dto, tags));
            if (entry == null)
            {
                return NotFound();
            }

            return Ok(EntryResponseDto.FromEntity(entry));
        }

        // Only called after model validation, so CheckIn/CheckOut are guaranteed to be set
        private static Entry ToEntity(EntryRequestDto dto, List<Tag> tags)
        {
            return new Entry
            {
                CheckIn = dto.CheckIn!.Value,
                CheckOut = dto.CheckOut!.Value,
                CategoryId = dto.CategoryId,
                Tags = tags
            };
        }
    }
}
