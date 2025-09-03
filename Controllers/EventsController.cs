using ApiAssessmentDotNet.Interfaces;
using ApiAssessmentDotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiAssessmentDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _service;

        public EventsController(IEventService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Event>>> GetEvents()
        {
            return await _service.GetEvents();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEvent(int id)
        {
            return await _service.GetEventById(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEvent(int id, Event updateEvent)
        {
            await _service.PutEvent(id, updateEvent);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEvent(int id)
        {
            await _service.DeleteEvent(id);
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Event>> PostEvent(Event postEvent)
        {
            return await _service.PostEvent(postEvent);
        }
    }
}