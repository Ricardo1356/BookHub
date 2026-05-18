namespace DAL.Models
{
    public class Publisher : BaseEntity
    {
        public required string Name { get; set; }
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
