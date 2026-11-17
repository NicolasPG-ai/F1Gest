
using System;
using System.Collections.Generic;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // CU4 - Añadir evento
        public Event AddEvent(int raceId, string description,
            int lap, DateTime timeStamp,
            IncidentType incidentType,
            IEnumerable<int> participationIds)
        {
            throw new NotImplementedException();
        }

        // CU5 - Revisar evento
        public void ReviewEvent(int notedEventId,
            UnderInvestigation decision)
        {
            throw new NotImplementedException();
        }
    }
}
