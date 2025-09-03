using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiAssessmentDotNet.Models
{
    public class Session
    {

        [Key]
        public int SessionId {  get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        [Required]
        [MaxLength(100)]
        public string Speaker { get; set; }
        

        public DateTime StartTime {  get; set; }
       
        public DateTime EndTime { get; set; }

        [ForeignKey(nameof(Event))]
        public int? EventId {  get; set; }
        [JsonIgnore]
        public Event? Event { get;set; }
        [JsonIgnore]
        public ICollection<SessionParticipants> SessionParticipants { get; set; }
    }
}
