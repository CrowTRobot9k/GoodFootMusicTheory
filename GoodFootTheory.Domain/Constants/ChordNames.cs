using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.Constants
{
    public static class ChordNames
    {
        public const string Major = "Major";
        public const string Minor = "Minor";
        public static List<string> AllChordNames = new List<string> { Major, Minor };
    }
}
