using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace project.MODELS
{
    public class To_Do
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Field { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public DateTime DateTime { get; set; }
        [Required]
        public TO_Do_Statues progress { get; set; } = TO_Do_Statues.pending;
    }

    public enum TO_Do_Statues
    {
        pending,
        progress,
        completed
    }
}
