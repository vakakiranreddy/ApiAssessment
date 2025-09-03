using ApiAssessmentDotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiAssessmentDotNet.Interfaces
{
    public interface IParticipantService
    {
        Task<Participant> RegisterParticipantForSession(Participant participant, int sessionId);
        Task<List<Participant>> GetParticipantsBySessionId(int sessionId);
    }
}