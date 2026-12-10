using System.ComponentModel.DataAnnotations;
using M223PunchclockDotnet.Model;

namespace M223PunchclockDotnet.Dto
{
    public class CategoryRequestDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
    }

    public class CategoryResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public static CategoryResponseDto FromEntity(Category category)
        {
            return new CategoryResponseDto
            {
                Id = category.Id,
                Title = category.Title
            };
        }
    }
}
