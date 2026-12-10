using System.ComponentModel.DataAnnotations;
using M223PunchclockDotnet.Model;

namespace M223PunchclockDotnet.Dto
{
    public class EntryRequestDto : IValidatableObject
    {
        // Nullable so a missing value arrives as null and [Required] can catch it
        // (a plain DateTime would silently default to 01.01.0001).
        [Required]
        public DateTime? CheckIn { get; set; }

        [Required]
        public DateTime? CheckOut { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckIn.HasValue && CheckOut.HasValue && CheckIn.Value >= CheckOut.Value)
            {
                yield return new ValidationResult(
                    "CheckIn must be before CheckOut.",
                    new[] { nameof(CheckIn), nameof(CheckOut) });
            }
        }
    }

    public class EntryResponseDto
    {

        public int Id { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        public static EntryResponseDto FromEntity(Entry entry)
        {
            return new EntryResponseDto
            {
                Id = entry.Id,
                CheckIn = entry.CheckIn,
                CheckOut = entry.CheckOut
            };
        }


    }

}




