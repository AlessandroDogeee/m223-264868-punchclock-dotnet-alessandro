using System.ComponentModel.DataAnnotations;

namespace M223PunchclockDotnet.Model
{
    public class Entry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Tag>? Tags { get; set; } = new List<Tag>();
    }
}
