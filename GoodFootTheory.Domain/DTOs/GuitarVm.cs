using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;

namespace GoodFootTheory.Domain.DTOs
{
    public class GuitarVm
    {
        public GuitarVm()
        {
        }

        public GuitarVm(List<MusicNote> allNotes, List<MusicNote> tuning, int numberOfFrets)
        {
            NumberOfFrets = numberOfFrets;
            NumberOfStrings = tuning.Count();
            Tuning = tuning;
            AllNotes = allNotes;
            Guitar = new Guitar(allNotes, tuning, numberOfFrets);
        }
        public int NoteId { get; set; }
        public int KeyId { get; set; }
        public int ChordId { get; set; }
        public string Display { get; set; }
        public int NumberOfStrings { get; set; }
        public int CurrentString { get; set; }
        public string CurrentNote { get; set; }
        public int CurrentFret { get; set; }
        public int NumberOfFrets { get; set; }
        public List<MusicNote> Tuning { get; set; }
        public List<MusicNote> AllNotes { get; set; }
        public List<string> AllNoteNames { get; set; } = NoteNames.AllNoteNames;
        public List<string> AllScaleNames { get; set; } = ScaleNames.AllScaleNames;
        public List<string> AllChordNames { get; set; } = ChordNames.AllChordNames;

        public Guitar Guitar { get; set; }
    }
}
