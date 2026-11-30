using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyClub.DTOs.Request;
using SurveyClub.DTOs.Response;
using SurveyClub.Mapping;
using SurveyClub.Models;
using SurveyClub.Services;
using System.Threading.Tasks;

namespace SurveyClub.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController(IPollsService service) : ControllerBase
    {
        private readonly IPollsService service = service;
        [HttpGet("All")]
        public async Task<IActionResult> all() {

            var res=await service.getAll();
            return res is null?Empty: Ok(res);
        
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> getById(int id)
        {
            var res =await service.getById(id);
            return res is null?NotFound(): Ok(res);


        }

        [HttpPost]
        public async Task<IActionResult> Add(PollRequest pollRequest)
        {
            var res= await service.add(pollRequest);

            return CreatedAtAction(nameof(getById), new { id = res.Id }, res);

        }

        [HttpDelete("{id:int}")]
        public async Task <IActionResult>remove(int id)
        {
            var deleted = await service.delete(id);
            if (!deleted)
                return NotFound();

            
            return NoContent();

        }

    }
}
