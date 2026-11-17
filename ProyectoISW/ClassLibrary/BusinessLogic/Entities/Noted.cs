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
        public Noted(string description, int lap, DateTime timeStamp, IncidentType incidentType = IncidentType.None, Race race = null, UnderInvestigation investigated = UnderInvestigation.None)
    : base(description, lap, timeStamp, race)
        {
            this.IncidentType = incidentType;
            this.Investigated = investigated;
        }

        public bool IsPendingSanction()
        {
            return this.Investigated == UnderInvestigation.Yes && this.Penalty == null;
        }

        public bool InvolvesParticipation(int participationId)
        {
            return this.InvolvedParticipants != null &&
                   this.InvolvedParticipants.Any(p => p.Id == participationId);
        }
    }


}

