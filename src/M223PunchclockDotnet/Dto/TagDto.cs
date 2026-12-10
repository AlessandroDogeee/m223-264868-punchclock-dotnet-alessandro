using System.ComponentModel.DataAnnotations;
using M223PunchclockDotnet.Model;

namespace M223PunchclockDotnet.Dto
{
    public class TagRequestDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
    }

    public class TagResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public static TagResponseDto FromEntity(Tag tag)
        {
            return new TagResponseDto
            {
                Id = tag.Id,
                Title = tag.Title
            };
        }
    }
}
