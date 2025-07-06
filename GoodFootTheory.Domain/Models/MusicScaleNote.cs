using System;
using System.Collections.Generic;

namespace GoodFootTheory.Domain.Models;

public partial class MusicScaleNote
{
    public int Id { get; set; }

    public int MusicScaleId { get; set; }

    public int? Interval { get; set; }
}
