using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ApiAssessmentDotNet.Models
{
    public class SessionParticipants
    {
        [ForeignKey(nameof(Session))]
        public int SessionId {  get; set; }
        [ForeignKey(nameof(Participant))]
        public int ParticipantId {  get; set; }

        
        public Session Session { get; set; }
        public Participant Participant { get; set; } 
    }
}
