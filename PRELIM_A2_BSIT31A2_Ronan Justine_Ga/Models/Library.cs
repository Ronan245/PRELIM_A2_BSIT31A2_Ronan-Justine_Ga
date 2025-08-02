namespace PRELIM_A2_BSIT31A2_Ronan_Justine_Ga.Models
{
    public class Library
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public List<Book> ListOfBooks { get; set; } = new List<Book>();
    }
}
