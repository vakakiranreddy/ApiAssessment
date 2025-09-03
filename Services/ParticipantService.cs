using ApiAssessmentDotNet.Data;
using ApiAssessmentDotNet.Interfaces;
using ApiAssessmentDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAssessmentDotNet.Services
{
    public class ParticipantService:IParticipantService
    {
        private readonly AppDbcontext _context;

        public ParticipantService(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<Participant> RegisterParticipantForSession(Participant participant, int sessionId)
        {

            _context.Participants.Add(participant);
            await _context.SaveChangesAsync();

            var sessionParticipant = new SessionParticipants
            {
                SessionId = sessionId,
                ParticipantId = participant.ParticipantId
            };

            _context.SessionParticipants.Add(sessionParticipant);
            await _context.SaveChangesAsync();

            return participant;
        }

        public async Task<List<Participant>> GetParticipantsBySessionId(int sessionId)
        {
            return await _context.SessionParticipants
                .Where(sp => sp.SessionId == sessionId)
                .Include(sp => sp.Participant)
                .Select(sp => sp.Participant)
                .ToListAsync();
        }
    }
}