using System.ComponentModel.DataAnnotations;

namespace M223PunchclockDotnet.Model
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<Entry>? Entries { get; set; } = new List<Entry>();
    }
}
