using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace M223PunchclockDotnet.Model
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public ICollection<Entry> Entries { get; set; } = new List<Entry>();
    }
}
