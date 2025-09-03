using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiAssessmentDotNet.Models
{
    public class Participant
    {

        [Key]
        public int ParticipantId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        [MaxLength(12)]
        public String Phone {  get; set; }
        [JsonIgnore]
        public ICollection<SessionParticipants> SessionParticipants { get; set; }
    }
}
