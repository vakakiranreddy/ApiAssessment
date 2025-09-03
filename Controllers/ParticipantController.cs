using ApiAssessmentDotNet.Interfaces;
using ApiAssessmentDotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiAssessmentDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantController : ControllerBase
    {
        private readonly IParticipantService _service;

        public ParticipantController(IParticipantService service)
        {
            _service = service;
        }

        [HttpPost("register/{sessionId}")]
        public async Task<ActionResult<Participant>> RegisterParticipantForSession(int sessionId, Participant participant)
        {
            return await _service.RegisterParticipantForSession(participant, sessionId);
        }

        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult<List<Participant>>> GetParticipantsBySessionId(int sessionId)
        {
            return await _service.GetParticipantsBySessionId(sessionId);
        }
    
    }
}