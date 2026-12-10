using System.ComponentModel.DataAnnotations;

namespace M223PunchclockDotnet.Model
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public ICollection<Entry>? Entries { get; set; } = new List<Entry>();
    }
}
