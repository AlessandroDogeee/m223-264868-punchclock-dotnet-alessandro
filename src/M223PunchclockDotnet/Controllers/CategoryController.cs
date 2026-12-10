using System.Net.Mime;
using M223PunchclockDotnet.Model;
using M223PunchclockDotnet.Service;
using Microsoft.AspNetCore.Mvc;
using M223PunchclockDotnet.Dto;


namespace M223PunchclockDotnet.Controllers
{
    [ApiController]
    [Route("categories")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }


        [HttpGet]
        [ProducesResponseType<List<CategoryResponseDto>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CategoryResponseDto>>> GetAllCategories()
        {
            var categories = await _categoryService.FindAll();
            return Ok(categories.Select(CategoryResponseDto.FromEntity).ToList());
        }

        [HttpGet("{id}")]
        [ProducesResponseType<CategoryResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryResponseDto>> GetCategoryById(int id)
        {
            var category = await _categoryService.FindById(id);
            if (category == null)
            {
                return NotFound();
            }

            return Ok(CategoryResponseDto.FromEntity(category));
        }

        [HttpPost()]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<CategoryResponseDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoryResponseDto>> CreateCategory(CategoryRequestDto dto)
        {
            var category = await _categoryService.AddCategory(new Category { Title = dto.Title });

            var response = CategoryResponseDto.FromEntity(category);
            return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, response);
        }

        [HttpPut("{id}")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<CategoryResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryResponseDto>> UpdateCategory(int id, CategoryRequestDto dto)
        {
            var category = await _categoryService.UpdateCategory(id, new Category { Title = dto.Title });
            if (category == null)
            {
                return NotFound();
            }

            return Ok(CategoryResponseDto.FromEntity(category));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType<CategoryResponseDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CategoryResponseDto>> DeleteCategory(int id)
        {
            var category = await _categoryService.FindById(id);
            if (category == null)
            {
                return NotFound();
            }

            // Entry -> Category uses DeleteBehavior.Restrict, so a category that is still in use can't be deleted
            if (await _categoryService.IsInUse(id))
            {
                return Problem(
                    detail: $"Category {id} is still used by entries and cannot be deleted.",
                    statusCode: StatusCodes.Status409Conflict);
            }

            await _categoryService.DeleteCategory(category);
            return Ok(CategoryResponseDto.FromEntity(category));
        }
    }

}