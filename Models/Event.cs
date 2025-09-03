using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiAssessmentDotNet.Models
{
    public class Event
    {
        [Key]
        public int EventId {  get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        [MaxLength(100)]
        public string Location { get; set; }

        public ICollection <Session> sessions { get; set; }

            
    }
}
