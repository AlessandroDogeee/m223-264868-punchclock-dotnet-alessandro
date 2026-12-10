using M223PunchclockDotnet.Model;

namespace M223PunchclockDotnet.Dto
{
    public class EntryDetailDto
    {
        public int Id { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        public CategoryResponseDto? Category { get; set; }

        public List<TagResponseDto> Tags { get; set; } = new List<TagResponseDto>();

        // Expects Category and Tags to be loaded (Include) on the entry
        public static EntryDetailDto FromEntity(Entry entry)
        {
            return new EntryDetailDto
            {
                Id = entry.Id,
                CheckIn = entry.CheckIn,
                CheckOut = entry.CheckOut,
                Category = entry.Category == null ? null : CategoryResponseDto.FromEntity(entry.Category),
                Tags = entry.Tags.Select(TagResponseDto.FromEntity).ToList()
            };
        }
    }
}
