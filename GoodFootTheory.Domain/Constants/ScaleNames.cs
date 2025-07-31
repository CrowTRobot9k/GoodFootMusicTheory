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
        public const string MelodicMinor = "Melodic Minor";
        public const string HarmonicMinor = "Harmonic Minor";
        public const string GypsyMajor = "Gypsy Major";
        public const string GypsyMinor = "Gypsy Minor";
        public const string PentatonicMajor = "Pentatonic Major";
        public const string PentatonicMinor = "Pentatonic Minor";
        public const string PentatonicBlues = "Pentatonic Blues";
        public static List<string> AllScaleNames = new List<string>() { 
            Major,Minor, 
            MelodicMinor,
            HarmonicMinor, 
            GypsyMajor,
            GypsyMinor,
            PentatonicMajor, 
            PentatonicMinor,
            PentatonicBlues
        };
    }
}
