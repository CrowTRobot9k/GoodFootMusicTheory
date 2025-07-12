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
                var tuning = await _musicTheoryService.GetTuning(new List<string> { NoteNames.E, NoteNames.A, NoteNames.D, NoteNames.G, NoteNames.B, NoteNames.E }, 6);
                var model = new GuitarVm(notes, tuning, 13);

                return new JsonResult(model);
            }
            catch (Exception ex)
            {
                return new JsonResult(HandleUIException(ex));
            }
        }

        [HttpPost]
        [Route("ViewGuitarFretboard")]
        public async Task<IActionResult> ViewGuitarFretboard([FromBody] GetGuitarFretBoardModel getModel)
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
