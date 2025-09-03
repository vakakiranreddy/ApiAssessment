using ApiAssessmentDotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiAssessmentDotNet.Interfaces
{
    public interface ISessionService
    {
        Task<List<Session>> GetSessionsByEventId(int EventId);
        Task<Session> PostSession(Session session);
    }
}
