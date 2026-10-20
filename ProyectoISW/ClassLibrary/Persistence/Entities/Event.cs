using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace F1Gest.Entities
{
    public partial class Event
    {
        // Propiedades propias
        public string Description { get; set; }
        public int Id { get; set; }
        public int Lap { get; set; }
        public DateTime TimeStamp { get; set; }

        // Relaciones
        public virtual ICollection<Participation> InvolvedParticipants { get; set; }
        public virtual Race Race { get; set; }
    }
}
