using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Noted : Event
    {
        // Constructor sin parámetros
        public Noted() : base()
        {
        }

        // Constructor con parámetros (Padre primero, luego propios alfabéticamente)
        public Noted(string description, int lap, DateTime timeStamp, Race race, IncidentType incidentType, UnderInvestigation investigated)
            : base(description, lap, timeStamp, race)
        {
            this.IncidentType = incidentType;
            this.Investigated = investigated;
        }
    }
}

