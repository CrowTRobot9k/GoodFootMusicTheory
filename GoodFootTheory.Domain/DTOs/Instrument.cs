using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoodFootTheory.Domain.DTOs
{
    public class Instrument
    {
        public List<MusicNote> GetTuning(string instrument)
        {
            if (InstrumentTunings.TuningMap.TryGetValue(instrument, out var tuning))
            {
                return tuning;
            }
            return InstrumentTunings.Guitar;
        }
    }
}
