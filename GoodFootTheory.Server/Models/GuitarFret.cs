using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;

namespace GoodFootTheory.Server.Models
{
    public class GuitarFret
    {
        public GuitarFret()
        {
        }

        public GuitarFret(MusicNote note)
        {
            FretNote = note;
            CssClass = "btn btn-default";
        }

        public MusicNote FretNote { get; set; }
        public string CssClass { get; set; }
    }
}
