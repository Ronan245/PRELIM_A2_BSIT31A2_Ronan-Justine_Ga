using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT31A2_Ronan_Justine_Ga.Models;

namespace PRELIM_A2_BSIT31A2_Ronan_Justine_Ga.Controllers
{
    public class LibraryController : Controller
    {
        private static List<Author> Authors = new();
        private static List<Book> Books = new();
        private static List<User> Users = new();
        private static Library Library = new() { Location = "Main Branch" };
        private static bool DataSeeded = false;

        public IActionResult Index()
        {
            if (!DataSeeded)
            {
                SeedData();
                DataSeeded = true;
            }

            Library.ListOfBooks = Books;
            return View((Library, Users));
        }
        public IActionResult Privacy()
        {
            Library.ListOfBooks = Books;
            return View((Library, Users));
        }

        public IActionResult AddBook(string title, string isbn, int authorId)
        {
            var author = Authors.FirstOrDefault(a => a.Id == authorId);
            if (author == null) return NotFound();

            var book = new Book
            {
                Id = Books.Count + 1,
                Title = title,
                ISBN = isbn,
                AuthorId = authorId,
                Author = author
            };

            Books.Add(book);
            author.Books.Add(book);

            return RedirectToAction("Index");
        }

        public IActionResult BorrowBook(int userId, int bookId)
        {
            var user = Users.FirstOrDefault(u => u.Id == userId);
            var book = Books.FirstOrDefault(b => b.Id == bookId);

            if (user == null || book == null || book.IsBorrowed) return NotFound();

            book.IsBorrowed = true;
            var borrowDate = DateTime.Now;

            user.BorrowedBooks.Add(new BorrowedBook
            {
                Id = user.BorrowedBooks.Count + 1,
                Book = book,
                DueDate = borrowDate.AddDays(14),
                BorrowedDate = borrowDate           
            });

            return RedirectToAction("Privacy");
        }


        public IActionResult ReturnBook(int userId, int bookId)
        {
            var user = Users.FirstOrDefault(u => u.Id == userId);
            var borrowed = user?.BorrowedBooks.FirstOrDefault(bb => bb.Book.Id == bookId && bb.ReturnedDate == null);

            if (borrowed == null) return NotFound();

            borrowed.ReturnedDate = DateTime.Now;
            borrowed.Book.IsBorrowed = false;

            return RedirectToAction("Privacy");
        }

        private void SeedData()
        {
            // Authors
            Authors.AddRange(new List<Author>
            {
                new Author { Id = 1, Name = "George Orwell"},
                new Author { Id = 2, Name = "J.K. Rowling"},
                new Author { Id = 3, Name = "J.R.R. Tolkien"},
                new Author { Id = 4, Name = "Suzanne Collins"},
                new Author { Id = 5, Name = "Dan Brown"},
                new Author { Id = 6, Name = "Stephen King"},
                new Author { Id = 7, Name = "Agatha Christie"},
                new Author { Id = 8, Name = "Neil Gaiman"}
            });

            // Books
            Books.AddRange(new List<Book>
            {
                new Book { Id = 1, Title = "1984", ISBN = "ISBN001", AuthorId = 1, Author = Authors[0], Genre = "Dystopian", PublicationYear = 1949, Publisher = "Secker & Warburg", Language = "English" },
                new Book { Id = 2, Title = "Animal Farm", ISBN = "ISBN002", AuthorId = 1, Author = Authors[0], Genre = "Political Satire", PublicationYear = 1945, Publisher = "Secker & Warburg", Language = "English" },
                new Book { Id = 3, Title = "Harry Potter 1", ISBN = "ISBN003", AuthorId = 2, Author = Authors[1], Genre = "Fantasy", PublicationYear = 1997, Publisher = "Bloomsbury", Language = "English" },
                new Book { Id = 4, Title = "Harry Potter 2", ISBN = "ISBN004", AuthorId = 2, Author = Authors[1], Genre = "Fantasy", PublicationYear = 1998, Publisher = "Bloomsbury", Language = "English" },
                new Book { Id = 5, Title = "The Hobbit", ISBN = "ISBN005", AuthorId = 3, Author = Authors[2], Genre = "Fantasy", PublicationYear = 1937, Publisher = "George Allen & Unwin", Language = "English" },
                new Book { Id = 6, Title = "The Fellowship", ISBN = "ISBN006", AuthorId = 3, Author = Authors[2], Genre = "Fantasy", PublicationYear = 1954, Publisher = "George Allen & Unwin", Language = "English" },
                new Book { Id = 7, Title = "Mockingjay", ISBN = "ISBN007", AuthorId = 4, Author = Authors[3], Genre = "Dystopian", PublicationYear = 2010, Publisher = "Scholastic", Language = "English" },
                new Book { Id = 8, Title = "Catching Fire", ISBN = "ISBN008", AuthorId = 4, Author = Authors[3], Genre = "Dystopian", PublicationYear = 2009, Publisher = "Scholastic", Language = "English" },
                new Book { Id = 9, Title = "Da Vinci Code", ISBN = "ISBN009", AuthorId = 5, Author = Authors[4], Genre = "Thriller", PublicationYear = 2003, Publisher = "Doubleday", Language = "English" },
                new Book { Id = 10, Title = "Angels & Demons", ISBN = "ISBN010", AuthorId = 5, Author = Authors[4], Genre = "Thriller", PublicationYear = 2000, Publisher = "Pocket Books", Language = "English" },
                new Book { Id = 11, Title = "Inferno", ISBN = "ISBN011", AuthorId = 5, Author = Authors[4], Genre = "Thriller", PublicationYear = 2013, Publisher = "Doubleday", Language = "English" },
                new Book { Id = 12, Title = "It", ISBN = "ISBN012", AuthorId = 6, Author = Authors[5], Genre = "Horror", PublicationYear = 1986, Publisher = "Viking", Language = "English" },
                new Book { Id = 13, Title = "The Shining", ISBN = "ISBN013", AuthorId = 6, Author = Authors[5], Genre = "Horror", PublicationYear = 1977, Publisher = "Doubleday", Language = "English" },
                new Book { Id = 14, Title = "Murder on the Orient Express", ISBN = "ISBN014", AuthorId = 7, Author = Authors[6], Genre = "Mystery", PublicationYear = 1934, Publisher = "Collins Crime Club", Language = "English" },
                new Book { Id = 15, Title = "And Then There Were None", ISBN = "ISBN015", AuthorId = 7, Author = Authors[6], Genre = "Mystery", PublicationYear = 1939, Publisher = "Collins Crime Club", Language = "English" },
                new Book { Id = 16, Title = "American Gods", ISBN = "ISBN016", AuthorId = 8, Author = Authors[7], Genre = "Fantasy", PublicationYear = 2001, Publisher = "William Morrow", Language = "English" },
                new Book { Id = 17, Title = "Coraline", ISBN = "ISBN017", AuthorId = 8, Author = Authors[7], Genre = "Fantasy", PublicationYear = 2002, Publisher = "Bloomsbury", Language = "English" },
                new Book { Id = 18, Title = "Harry Potter 3", ISBN = "ISBN018", AuthorId = 2, Author = Authors[1], Genre = "Fantasy", PublicationYear = 1999, Publisher = "Bloomsbury", Language = "English" },
                new Book { Id = 19, Title = "Harry Potter 4", ISBN = "ISBN019", AuthorId = 2, Author = Authors[1], Genre = "Fantasy", PublicationYear = 2000, Publisher = "Bloomsbury", Language = "English" },
                new Book { Id = 20, Title = "Lord of the Rings", ISBN = "ISBN020", AuthorId = 3, Author = Authors[2], Genre = "Fantasy", PublicationYear = 1954, Publisher = "George Allen & Unwin", Language = "English" },
                new Book { Id = 21, Title = "The Hunger Games", ISBN = "ISBN021", AuthorId = 4, Author = Authors[3], Genre = "Dystopian", PublicationYear = 2008, Publisher = "Scholastic", Language = "English" },
                new Book { Id = 22, Title = "Digital Fortress", ISBN = "ISBN022", AuthorId = 5, Author = Authors[4], Genre = "Techno-thriller", PublicationYear = 1998, Publisher = "St. Martin's Press", Language = "English" },
                new Book { Id = 23, Title = "The Institute", ISBN = "ISBN023", AuthorId = 6, Author = Authors[5], Genre = "Horror", PublicationYear = 2019, Publisher = "Scribner", Language = "English" },
                new Book { Id = 24, Title = "A Caribbean Mystery", ISBN = "ISBN024", AuthorId = 7, Author = Authors[6], Genre = "Mystery", PublicationYear = 1964, Publisher = "Collins Crime Club", Language = "English" },
                new Book { Id = 25, Title = "Neverwhere", ISBN = "ISBN025", AuthorId = 8, Author = Authors[7], Genre = "Fantasy", PublicationYear = 1996, Publisher = "BBC Books", Language = "English" }
            });


            foreach (var book in Books)
            {
                var author = Authors.First(a => a.Id == book.AuthorId);
                author.Books.Add(book);
            }

            // Users
            Users.AddRange(new List<User>
            {
                new User { Id = 1, Username = "tanjiroKamado", Email = "tanjiro.kamado@gmail.com" },
                new User { Id = 2, Username = "lelouchLamperouge", Email = "lelouch.lamperouge@yahoo.com" },
                new User { Id = 3, Username = "asunaYuuki", Email = "asuna.yuuki@gmail.com" },
                new User { Id = 4, Username = "killuaZoldyck", Email = "killua.zoldyck@yahoo.com" },
                new User { Id = 5, Username = "hinataShoyo", Email = "hinata.shoyo@gmail.com" },
                new User { Id = 6, Username = "mikasaAckerman", Email = "mikasa.ackerman@yahoo.com" },
                new User { Id = 7, Username = "kurisuMakise", Email = "kurisu.makise@gmail.com" },
                new User { Id = 8, Username = "gojoSatoru", Email = "gojo.satoru@yahoo.com" }
            });

            // Borrowing 
            void Borrow(User user, int bookId, int daysAgo, int? returnAfterDays = null)
            {
                var book = Books.First(b => b.Id == bookId);
                var borrowDate = DateTime.Now.AddDays(-daysAgo);
                var returnDate = returnAfterDays.HasValue ? borrowDate.AddDays(returnAfterDays.Value) : (DateTime?)null;
                var dueDate = borrowDate.AddDays(14); 

                book.IsBorrowed = returnDate == null;

                user.BorrowedBooks.Add(new BorrowedBook
                {
                    Id = user.BorrowedBooks.Count + 1,
                    Book = book,
                    BorrowedDate = borrowDate,
                    ReturnedDate = returnDate,
                    DueDate = dueDate,
                });
            }


            // Sample borrowed books
            Borrow(Users[0], 1, 10);
            Borrow(Users[0], 3, 20, 15);
            Borrow(Users[1], 5, 3);
            Borrow(Users[1], 8, 5, 2);
            Borrow(Users[1], 12, 30);
            Borrow(Users[2], 15, 18, 10);
            Borrow(Users[3], 21, 2);
            Borrow(Users[4], 9, 14, 5);
            Borrow(Users[4], 13, 1);
            Borrow(Users[5], 17, 6);
            Borrow(Users[5], 18, 8, 4);
            Borrow(Users[6], 25, 12);
            Borrow(Users[6], 6, 15, 10);
            Borrow(Users[7], 2, 20, 10);
            Borrow(Users[7], 4, 4);
        }
    }
}
