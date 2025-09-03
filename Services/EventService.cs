using ApiAssessmentDotNet.Data;
using ApiAssessmentDotNet.Interfaces;
using ApiAssessmentDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAssessmentDotNet.Services
{
    public class EventService: IEventService
    {
        private readonly AppDbcontext _context;

        public EventService(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<List<Event>> GetEvents()
        {
            return await _context.Events.Include(e => e.sessions).ToListAsync();
        }

        public async Task<Event> GetEventById(int id)
        {
            return await _context.Events.FindAsync(id);
        }

        public async Task PutEvent(int id, Event updateEvent)
        {
            var eventEntity = await _context.Events.FindAsync(id);
            eventEntity.Title = updateEvent.Title;
            eventEntity.Description = updateEvent.Description;
            eventEntity.Date = updateEvent.Date;
            eventEntity.Location = updateEvent.Location;

            _context.Entry(eventEntity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEvent(int id)
        {
            var eventEntity = await _context.Events.FindAsync(id);
            _context.Events.Remove(eventEntity);
            await _context.SaveChangesAsync();
        }

        public async Task<Event> PostEvent(Event postEvent)
        {
            var eventEntity = new Event
            {
                Title = postEvent.Title,
                Description = postEvent.Description,
                Date = postEvent.Date,
                Location = postEvent.Location
            };

            _context.Events.Add(eventEntity);
            await _context.SaveChangesAsync();
            return eventEntity;
        }
    }
}