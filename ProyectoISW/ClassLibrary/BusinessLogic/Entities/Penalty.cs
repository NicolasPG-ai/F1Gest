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



        public Penalty(
            PenaltyApplication application,
            PenaltyType type,
            Noted notedEvent,
            Participation participation)
        {
            Application = application;
            Type = type;
            NotedEvent = notedEvent;
            Participation = participation;
            ServedDuringRace = false;
        }


    }
}

