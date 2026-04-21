using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDo.API.Data
{
    [Table("Item")]
    public class ToDoActivity
    {
        [Key]
        public int itemId { get; set; }
        [Required]
        [MaxLength(50)]
        public string title { get; set; } = string.Empty;
        [Required, MaxLength(500)]
        public string description { get; set; } = string.Empty;
        [Required]
        public int statusId { get; set; }
        [Required]
        public int eventId { get; set; }


        [ForeignKey("eventId")]
        public Event? Event { get; set; }
        [ForeignKey("statusId")]
        public Status? Status { get; set; }
    }
}
