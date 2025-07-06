using System;
using System.Collections.Generic;

namespace GoodFootTheory.Domain.Models;

public partial class MusicScale
{
    public int Id { get; set; }

    public string? ScaleName { get; set; }
    public virtual ICollection<MusicScaleNote>? ScaleNotes { get; set; }

}
