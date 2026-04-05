using System;
using System.Collections.Generic;
using System.Text;

namespace Jamila_library_management
{
    public struct Bookcode
    {
        public string Section { get; set; }
        public int Number { get; set; }

        public override string ToString()
        {
            return $"{Section}-{Number}";
        }
    }
}
