using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Participation
    {
        public Participation()
        {
            Events = new List<Event>();
            Penalties = new List<Penalty>();
        }

        public Participation(Contract contract, Race race) : this()
        {
            // No se asigna Id: lo dará EF
            this.FinalRacePosition = 0;
            this.Points = 0;
            this.Status = ResultStatus.None;
            this.RaceTime = null;

            // Relaciones a 1
            Contract = contract;
            Race = race;
        }
    }
}

