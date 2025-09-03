using ApiAssessmentDotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiAssessmentDotNet.Interfaces
{
    public interface IEventService
    {
        Task<List<Event>> GetEvents();
        Task<Event> GetEventById(int id);
        Task PutEvent(int id, Event updateEvent);
        Task DeleteEvent(int id);
        Task<Event> PostEvent(Event postEvent);
    }
}