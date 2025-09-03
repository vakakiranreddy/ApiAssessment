using ApiAssessmentDotNet.Interfaces;
using ApiAssessmentDotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiAssessmentDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService _service;

        public SessionController(ISessionService service)
        {
            _service = service;
        }
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<List<Session>>> GetSessionsByEventId(int eventId)
        {
            return await _service.GetSessionsByEventId(eventId);
        }

        [HttpPost]
        public async Task<ActionResult<Session>> PostSession(Session session)
        {
            return await _service.PostSession(session);
        }
    }
}