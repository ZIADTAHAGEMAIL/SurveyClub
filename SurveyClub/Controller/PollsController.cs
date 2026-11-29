using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyClub.Models;
using SurveyClub.Services;
using System.Threading.Tasks;

namespace SurveyClub.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController(PollsService service) : ControllerBase
    {
        private readonly PollsService service = service;
        [HttpGet("All")]
        public async Task<IActionResult> all() {

            var res=await service.GetAllAsync();
            return res is null?Empty: Ok(res);
        
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            var res =await service.GetByIdAsync(id);
            return res is null?NotFound(): Ok(res);


        }

        [HttpPost]
        public async Task<IActionResult> Add(Polls poll)
        {
            var res= await service.AddAsync(poll);

            return Created();

        }

        [HttpDelete("{id}")]
        public async Task <IActionResult>remove(int id)
        {
            var deleted = await service.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            
            return NoContent();

        }

    }
}
