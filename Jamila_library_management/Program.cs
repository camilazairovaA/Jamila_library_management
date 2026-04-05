using Jamila_library_management;
using System.Reflection.PortableExecutable;


        Bookcode code1 = new Bookcode { Section = "S", Number = 1 };
        Bookcode code2 = new Bookcode { Section = "B", Number = 2 };
        Bookcode code3 = new Bookcode { Section = "C", Number = 3 };

        Book b1 = new Book
        {
            Title = "Sonuncu olen umidlerdir",
            Author = "Varis",
            BookCode = code1,
            CreatedAt = DateTime.Now
        };

        Book b2 = new Book
        {
            Title = "Bu seherde kimse yoxdur",
            Author = "Rovsan Abdullaoglu",
            BookCode = code2,
            CreatedAt = DateTime.Now.AddDays(-4)
        };

        Book b3 = new Book
        {
            Title = "Cinayet ve Ceza",
            Author = "Dostoyevsky",
            BookCode = code3,
            CreatedAt = DateTime.Now.AddDays(-15)
        };

        LibraryBook l1 = new LibraryBook { Book = b1 };
        LibraryBook l2 = new LibraryBook { Book = b2 };
        LibraryBook l3 = new LibraryBook { Book = b3 };

        l1.Borrow();
        l1.Return();

        l2.Borrow();
        l2.Borrow();

        l3.Return();
        l3.Borrow();

        Console.WriteLine(b1.CreatedAt.IsNew());
        Console.WriteLine(b2.CreatedAt.IsNew());
        Console.WriteLine(b3.CreatedAt.IsNew());
    