using System.ComponentModel.DataAnnotations.Schema;

namespace BuradayimManagement.Entities
{
    public class Task : Entity
    {
        public string Content { get; set; }
        public bool IsCompleted { get; set; }
        public string? Reason { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
