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
        public Guitar(List<MusicNote> allNotes, List<MusicNote> tuning, int numberOfFrets, int numberOfStrings)
        {
            if (tuning.Count < numberOfStrings)
            {
                var stringsToAdd = numberOfStrings - tuning.Count;
                var last = tuning.Last();
                var lastRootNote = allNotes.FirstOrDefault(n => n.NoteName == last.NoteName && n.Octave == last.Octave);
                //Add to bottom of tuning
                if (lastRootNote != null)
                {
                    for (var i = 1; i <= stringsToAdd; i++)
                    {
                        var noteToAdd = allNotes.FirstOrDefault(n => n.Id == lastRootNote.Id - (5 * i));
                        tuning.Add(noteToAdd);
                    }
                }
                // add to top of tuning
                else
                {
                    var first = tuning.FirstOrDefault();
                    var firstRootNote = allNotes.FirstOrDefault(n => n.NoteName == first.NoteName && n.Octave == first.Octave);
                    if (firstRootNote != null)
                    {
                        for (var i = 1; i <= stringsToAdd; i++)
                        {
                            var noteToAdd = allNotes.FirstOrDefault(n => n.Id == firstRootNote.Id + (5 * i));
                            tuning.Add(noteToAdd);
                        }
                    }
                }
            }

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
