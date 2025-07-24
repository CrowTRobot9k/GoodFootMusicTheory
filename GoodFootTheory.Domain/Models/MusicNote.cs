using GoodFootTheory.Domain.Constants;
using System;
using System.Collections.Generic;

namespace GoodFootTheory.Domain.Models;

public partial class MusicNote
{
    public int Id { get; set; }

    public string NoteName { get; set; }
    public int Octave { get; set; }    
}
