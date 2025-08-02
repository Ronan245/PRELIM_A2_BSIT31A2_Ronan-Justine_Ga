namespace PRELIM_A2_BSIT31A2_Ronan_Justine_Ga.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
