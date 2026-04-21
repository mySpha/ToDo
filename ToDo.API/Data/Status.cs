using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDo.API.Data
{
    [Table("Status")]
    public class Status
    {
        [Key]
        public int statusId { get; set; }
        [Required, MaxLength(20)]
        public string statusName { get; set; } = string.Empty;
    }
}
