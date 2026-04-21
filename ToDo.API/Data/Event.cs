using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDo.API.Data
{
    [Table("Events")]
    public class Event
    {
        [Key]
        public int EventId { get; set; }
        [Required, MaxLength(100)]
        public string? EventName { get; set; }
        [Required]
        public DateTime EventDate { get; set; }

        public ICollection<ToDoActivity>? Items { get; set; }
    }
}
