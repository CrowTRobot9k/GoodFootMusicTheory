using GoodFootTheory.Domain.Constants;
using GoodFootTheory.Domain.DTOs;
using GoodFootTheory.Infrastructure.Services;
using GoodFootTheory.SqlDb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GoodFootTheory.Server.Controllers
{
    public class GuitarTheoryController : GoodFootTheoryBaseController
    {
        private readonly IMusicTheoryService _musicTheoryService;
        public GuitarTheoryController(ILogger<GuitarTheoryController> logger, IGoodFootTheoryDbContext dbContext)
            : base(logger, dbContext)
        {
            _musicTheoryService = new MusicTheoryService(logger, dbContext);
        }
        //
        [HttpGet]
        [Route("GetGuitarFretboard")]
        public async Task<IActionResult> GetGuitarFretboard()
        {
            try
            {
                var notes = await _musicTheoryService.GetNotes(new List<string>());
                var tuning = InstrumentTunings.Guitar;
                var model = new GuitarVm(notes, tuning, 13,6);

                return new JsonResult(model);
            }
            catch (Exception ex)
            {
                return new JsonResult(HandleUIException(ex));
            }
        }

        [HttpPost]
        [Route("ViewGuitarFretboard")]
        public async Task<IActionResult> ViewGuitarFretboard([FromBody] GetFretBoardModel getModel)
        {
            try
            {
                var model = await _musicTheoryService.GetGuitarVm(getModel);

                return new JsonResult(model);
            }
            catch (Exception ex)
            {
                return new JsonResult(HandleUIException(ex));
            }
        }


    }
}
