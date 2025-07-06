using System;
using System.Collections.Generic;

namespace GoodFootTheory.Domain.Models;
public partial class Chord
{
    public int Id { get; set; }
    public string? ChordName { get; set; }
    public virtual ICollection<ChordNote>? ChordNotes { get; set; }

}
