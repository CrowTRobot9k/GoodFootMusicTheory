using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;

namespace GoodFootTheory.Domain.DTOs
{
    public class GuitarString
    {
        public GuitarString()
        {
        }
        public MusicNote StringRootNote { get; set; }
        public List<GuitarFret> Frets { get; set; }
        public GuitarString(MusicNote startNote, List<MusicNote> allNotes, int numberOfFrets)
        {
            Frets = new List<GuitarFret>();

            var startIndex = allNotes.IndexOf(startNote);
            var iter = 0;
            while (Frets.Count < numberOfFrets)
            {

                if (startIndex + iter >= allNotes.Count())
                {
                    startIndex = 0;
                    iter = 0;
                }
                Frets.Add(new GuitarFret(allNotes[startIndex + iter]));

                iter++;
            }

            StringRootNote = startNote;
        }

        public void ShowScale(MusicNote startNote, MusicScale scale)
        {
            var rootNotes = Frets.FindAll(n => n.FretNote.NoteName == startNote.NoteName);

            rootNotes.ForEach(i => i.CssClass = "scale-note");

            var beginFret = Frets.FirstOrDefault(n => n.FretNote.NoteName == startNote.NoteName);
            var startIndex = Frets.IndexOf(beginFret);

            var loopTwice = Frets.Count() <= 13 ? 1 : 0;
            for (var i = 0; i < scale.ScaleNotes.Count(); i++)
            {

                var interval = (int)scale.ScaleNotes.ToList()[i].Interval;

                startIndex = startIndex + interval;

                //set octaves if hits octave.
                if (startIndex == Frets.Count() - 1)
                {
                    Frets[0].CssClass = "scale-note";
                }

                //add one to what is virtually a linked list.
                Frets[startIndex < Frets.Count() ? startIndex : startIndex % Frets.Count() + 1].CssClass = "scale-note";

                //loop twice for all frets.
                if (i == scale.ScaleNotes.Count() - 1 && loopTwice == 0)
                {
                    i = -1;
                    loopTwice = 1;
                }
            }
        }

        public void ShowChord(List<MusicNote> notesInChord, int startFret)
        {
            var chordNote = Frets.GetRange(startFret, Frets.Count() - startFret)
                .FirstOrDefault(i => notesInChord.Select(n => n.NoteName).Contains(i.FretNote.NoteName));

            if (chordNote != null)
            {
                chordNote.CssClass = "chord-note";
            }
        }
    }
}
