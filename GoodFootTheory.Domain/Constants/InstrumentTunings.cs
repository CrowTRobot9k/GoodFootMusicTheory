using GoodFootTheory.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.Constants
{
    public static class InstrumentTunings
    {
        public static List<MusicNote> Guitar = new List<MusicNote>()
        {
            new MusicNote { NoteName = "E", Octave = 4 },
            new MusicNote { NoteName = "B", Octave = 3 },
            new MusicNote { NoteName = "G", Octave = 3 },
            new MusicNote { NoteName = "D", Octave = 3 },
            new MusicNote { NoteName = "A", Octave = 2 },
            new MusicNote { NoteName = "E", Octave = 2 }
        };
        public static List<MusicNote> Bass = new List<MusicNote>()
        {
            new MusicNote { NoteName = "G", Octave = 2 },
            new MusicNote { NoteName = "D", Octave = 2 },
            new MusicNote { NoteName = "A", Octave = 1 },
            new MusicNote { NoteName = "E", Octave = 1 },
        };
        public static Dictionary<string, List<MusicNote>> TuningMap = new Dictionary<string, List<MusicNote>>()
        { 
            {InstrumentNames.Guitar,Guitar},
            {InstrumentNames.Bass,Bass},
        };
    }
}
