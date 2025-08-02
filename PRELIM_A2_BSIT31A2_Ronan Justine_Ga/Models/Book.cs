namespace PRELIM_A2_BSIT31A2_Ronan_Justine_Ga.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public bool IsBorrowed { get; set; } = false;

        public string Genre { get; set; }
        public int PublicationYear { get; set; }
        public string Publisher { get; set; }
        public string Language { get; set; }
    }


}
