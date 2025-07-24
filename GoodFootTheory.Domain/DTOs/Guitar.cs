using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;

namespace GoodFootTheory.Domain.DTOs
{
    public class Guitar
    {
        public Guitar()
        {
        }

        //Special Tuning
        public Guitar(List<MusicNote> allNotes, List<MusicNote> tuning, int numberOfFrets)
        {
            GuitarStrings = new List<GuitarString>();
            foreach (var openString in tuning)
            {
                var guitarString = new GuitarString(allNotes.FirstOrDefault(i => i.NoteName == openString.NoteName && i.Octave == openString.Octave), allNotes, numberOfFrets);
                GuitarStrings.Add(guitarString);
            }
        }

        public void ShowScale(MusicNote startNote, MusicScale scale)
        {
            foreach (var guitarString in GuitarStrings)
            {
                guitarString.ShowScale(startNote, scale);
            }
        }

        public void ShowChord(List<MusicNote> allNotes, MusicNote rootNote, Chord chord, int startFret)
        {
            var notesInChord = new List<MusicNote>();

            notesInChord.Add(rootNote);
            foreach (var note in chord.ChordNotes)
            {
                var start = allNotes.IndexOf(notesInChord.Last());
                var interval = start + (int)note.Interval;
                var noteToAdd = allNotes[interval < allNotes.Count() ? interval : interval % allNotes.Count()];
                notesInChord.Add(noteToAdd);
            }

            foreach (var guitarString in GuitarStrings)
            {
                guitarString.ShowChord(notesInChord, startFret);
            }
        }

        public List<GuitarString> GuitarStrings { get; set; }
    }
}
