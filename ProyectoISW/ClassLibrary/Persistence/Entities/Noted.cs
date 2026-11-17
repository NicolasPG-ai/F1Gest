using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Noted : Event
    {
        // Propiedades propias
        public IncidentType IncidentType { get; set; }
        public UnderInvestigation Investigated { get; set; }

        // Relaciones
        public virtual Penalty Penalty { get; set; }
    }
}