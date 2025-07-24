using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.DTOs
{
    public class GetFretBoardModel
    {
        public GetFretBoardModel()
        {
        }
        public string Instrument { get; set; }
        public bool ResetTuning { get; set; }
        public string CurrentKeyName { get; set; } = NoteNames.E;
        public int? CurrentOctave { get; set; }
        public string CurrentChordName { get; set; } = ChordNames.Major;
        public string CurrentScaleName { get; set; } = ScaleNames.Major;
        public List<MusicNote> OpenStringNotes { get; set; } = new List<MusicNote>();
        public int NumberOfStrings { get; set; } = 6;
        public int NumberOfFrets { get; set; } = 12;
        public int? CurrentString { get; set; }
        public string? CurrentNote { get; set; }
        public int? CurrentFret { get; set; }
    }
}
