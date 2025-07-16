using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.Constants
{
    public static class NoteNames
    {
        public const string A = "A";
        public const string ASharpBFlat = "A#/Bb";
        public const string B = "B";
        public const string C = "C";
        public const string CSharpDFlat = "C#/Db";
        public const string D = "D";
        public const string DSharpEFlat = "D#/Eb";
        public const string E = "E";
        public const string F = "F";
        public const string FSharpGFlat = "F#/Gb";
        public const string G = "G";
        public const string GSharpAFlat = "G#/Ab";
        public static List<string> AllNoteNames = new List<string>() 
        { 
            A,
            ASharpBFlat,
            B,
            C,
            CSharpDFlat,
            D,
            DSharpEFlat,
            E,
            F,
            FSharpGFlat,
            G,
            GSharpAFlat
        };

    }
}
