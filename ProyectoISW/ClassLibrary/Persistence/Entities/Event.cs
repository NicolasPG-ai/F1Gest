using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Event
    {
        // Propiedades propias
        public string Description { get; set; }

        [Key]
        public int Id { get; set; }
        public int Lap { get; set; }
        public DateTime TimeStamp { get; set; }

        // Relaciones
        public virtual ICollection<Participation> InvolvedParticipants { get; set; }
        [Required]
        public virtual Race Race { get; set; }

        
        public void AddParticipant(Participation aParticipation)
        {
            if (InvolvedParticipants == null)
            {
                InvolvedParticipants = new List<Participation>();
            }
            if (aParticipation != null && !InvolvedParticipants.Contains(aParticipation))
            {
                InvolvedParticipants.Add(aParticipation);
            }
        }
    }
}
