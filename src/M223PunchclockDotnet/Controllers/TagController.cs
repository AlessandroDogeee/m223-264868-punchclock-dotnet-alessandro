using System.Net.Mime;
using M223PunchclockDotnet.Model;
using M223PunchclockDotnet.Service;
using Microsoft.AspNetCore.Mvc;
using M223PunchclockDotnet.Dto;
namespace M223PunchclockDotnet.Controllers
{
    [ApiController]
    [Route("tags")]
    public class TagController : ControllerBase
    {
        private readonly TagService _tagService;

        public TagController(TagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet]
        [ProducesResponseType<List<TagResponseDto>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TagResponseDto>>> GetAllTags()
        {
            var tags = await _tagService.FindAll();
            return Ok(tags.Select(TagResponseDto.FromEntity).ToList());
        }

        [HttpGet("{id}")]
        [ProducesResponseType<TagResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TagResponseDto>> GetTagById(int id)
        {
            var tag = await _tagService.FindById(id);
            if (tag == null)
            {
                return NotFound();
            }

            return Ok(TagResponseDto.FromEntity(tag));
        }

        [HttpPost()]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<TagResponseDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TagResponseDto>> CreateTag(TagRequestDto dto)
        {
            var tag = await _tagService.AddTag(new Tag { Title = dto.Title });

            var response = TagResponseDto.FromEntity(tag);
            return CreatedAtAction(nameof(GetTagById), new { id = tag.Id }, response);
        }

        [HttpPut("{id}")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<TagResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TagResponseDto>> UpdateTag(int id, TagRequestDto dto)
        {
            var tag = await _tagService.UpdateTag(id, new Tag { Title = dto.Title });
            if (tag == null)
            {
                return NotFound();
            }

            return Ok(TagResponseDto.FromEntity(tag));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType<TagResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TagResponseDto>> DeleteTag(int id)
        {
            var tag = await _tagService.FindById(id);
            if (tag == null)
            {
                return NotFound();
            }

            // Links in entry_tag are removed automatically (ON DELETE CASCADE); the entries themselves remain
            await _tagService.DeleteTag(tag);
            return Ok(TagResponseDto.FromEntity(tag));
        }

    }
}