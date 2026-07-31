using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    // Part 3: lookup table with predefined categories (Conference, Wedding, etc.)
    public class EventType
    {
        public int EventTypeId { get; set; }

        [Required]
        [Display(Name = "Event Type")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Event>? Events { get; set; }
    }
}
