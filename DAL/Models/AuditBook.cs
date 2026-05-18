using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class AuditBook : BaseEntity
    {
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public virtual Book Book { get; set; } = null!;
        
        [ForeignKey("User")]
        public int EditorId { get; set; }
        public virtual User Editor { get; set; } = null!;
        
        public int EditCount { get; set; } = 0;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
