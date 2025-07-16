using GoodFootTheory.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.DTOs
{
    public class GetGuitarFretBoardModel
    {
        public GetGuitarFretBoardModel()
        {
        }
        public string CurrentKeyName { get; set; } = NoteNames.E;
        public string CurrentChordName { get; set; } = ChordNames.Major;
        public string CurrentScaleName { get; set; } = ScaleNames.Major;
        public List<string> OpenStringNoteNames { get; set; } = new List<string> { NoteNames.E, NoteNames.A, NoteNames.D, NoteNames.G, NoteNames.B, NoteNames.E };
        public int NumberOfStrings { get; set; } = 6;
        public int NumberOfFrets { get; set; } = 12;
        public int? CurrentString { get; set; }
        public string? CurrentNote { get; set; }
        public int? CurrentFret { get; set; }
    }
}
