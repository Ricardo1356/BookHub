namespace DAL.Models
{
    public class Author : BaseEntity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
