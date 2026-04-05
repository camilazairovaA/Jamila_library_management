using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_library_management
{
   public class LibraryBook : IBorrowable
    {
        public Book Book { get; set; }
        
        private bool IsBorrowed = false;
        public void Borrow()
        {
            if (IsBorrowed)
            {
                Console.WriteLine("Already borrowed");
            }
            else
            {
                IsBorrowed = true;
                Console.WriteLine("Book borrowed");
            }
        }

       public void Return()
        {
            if (!IsBorrowed)
            {
                Console.WriteLine("Book is not borrowed");
            }
            else
            {
                IsBorrowed = false;
                Console.WriteLine("Book returned");
            }
        }
    }
}
