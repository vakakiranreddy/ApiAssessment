using ApiAssessmentDotNet.Data;
using ApiAssessmentDotNet.Interfaces;
using ApiAssessmentDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAssessmentDotNet.Services
{
    public class SessionService:ISessionService
    {
        private readonly AppDbcontext _context;

        public SessionService(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<List<Session>> GetSessionsByEventId(int EventId)
        {
            return await _context.Sessions
                .Where(s => s.EventId == EventId)
                .ToListAsync();
        }

        public async Task<Session> PostSession(Session session)
        {
            var sessionEntity = new Session
            {
                Title = session.Title,
                Speaker = session.Speaker,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                EventId = session.EventId
            };

            _context.Sessions.Add(sessionEntity);
            await _context.SaveChangesAsync();

            return sessionEntity;
        }
    }
}