
using System;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // CU6 - Investigar evento
        public Penalty InvestigateEvent(int notedEventId,
            int participationId, bool sanctionRequired,
            PenaltyApplication application, PenaltyType type)
        {
            throw new NotImplementedException();
        }

        // CU7 - Castigar evento
        public Penalty PunishEvent(int notedEventId,
            int participationId,
            PenaltyApplication application, PenaltyType type)
        {
            throw new NotImplementedException();
        }
    }
}
