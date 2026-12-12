using F1Gest.Services;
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

        // CU5 - Comprobar si está pendiente de revisión
        public bool IsPendingReview()
        {
            return this.Investigated == UnderInvestigation.None;
        }

        // CU5 - Revisar evento
        public void Review(UnderInvestigation decision)
        {
            if (decision != UnderInvestigation.Yes &&
                decision != UnderInvestigation.NotNecessary)
            {
                throw new ServiceException(
                    "La decisión de revisión no es válida.");
            }

            if (!IsPendingReview())
            {
                throw new ServiceException(
                    "El evento ya ha sido revisado.");
            }

            this.Investigated = decision;
        }

        // CU6 - Comprobar si está pendiente de sanción
        public bool IsPendingSanction()
        {
            return this.Investigated == UnderInvestigation.Yes && this.Penalty == null;
        }

        // CU7 - Comprobar si un piloto está involucrado
        public bool InvolvesParticipation(int participationId)
        {
            return this.InvolvedParticipants != null &&
                   this.InvolvedParticipants.Any(p => p.Id == participationId);
        }
    }


}

