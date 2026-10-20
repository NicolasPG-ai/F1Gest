using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty
    {
        public Penalty()
        {
        }


        public Penalty(PenaltyApplication application, bool servedDuringRace, PenaltyType type, Noted notedEvent, Participation participation)
        {
            this.Application = application;
            this.ServedDuringRace = servedDuringRace;
            this.Type = type;
            this.NotedEvent = notedEvent;
            this.Participation = participation;
        }

    }
}

