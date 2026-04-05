using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_library_management
{
   public static class Extension
    {
        public static bool IsNew (this DateTime date)
        {
            return (DateTime.Now - date).TotalDays <= 7;
        }
}
}
