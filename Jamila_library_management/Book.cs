using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_library_management
{
   public record Book
    {
        public string Title { get; init; }
        public string Author { get; init; }
        public Bookcode BookCode { get; init; }
        public DateTime CreatedAt { get; init; }

    }
}
