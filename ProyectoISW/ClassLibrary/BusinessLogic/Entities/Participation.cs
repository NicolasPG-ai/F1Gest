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

        public Participation(int finalRacePosition, int points, ResultStatus status, Contract contract, Race race) : this()
        {
            // No se asigna Id: lo dará EF
            this.FinalRacePosition = finalRacePosition;
            this.Points = points;
            this.Status = status; // this.Status = ResultStatus.None depende si se define por parámetro o por constructor
            this.RaceTime = null;

            // Relaciones a 1
            Contract = contract;
            Race = race;
        }
    }
}

