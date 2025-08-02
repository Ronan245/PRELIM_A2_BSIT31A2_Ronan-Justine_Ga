namespace PRELIM_A2_BSIT31A2_Ronan_Justine_Ga.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public List<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
    }
}
