using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.Constants
{
    public static class ScaleNames
    {
        public const string Major = "Major";
        public const string Minor = "Minor";
        public const string HarmonicMinor = "Harmonic Minor";
        public const string Pentatonic = "Pentatonic";
        public static List<string> AllScaleNames = new List<string>() { Major,Minor,HarmonicMinor,Pentatonic};
    }
}
