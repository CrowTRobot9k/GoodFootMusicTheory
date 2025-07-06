using System;
using System.Collections.Generic;

namespace GoodFootTheory.Domain.Models;

public partial class ChordNote
{
    public int Id { get; set; }

    public int ChordId { get; set; }

    public int? Interval { get; set; }
}
