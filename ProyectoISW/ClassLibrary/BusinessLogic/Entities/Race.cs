using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Race
    {
        public Race()
        {
            Participations = new List<Participation>();
            Events = new List<Event>();
        }

        public Race(DateTime date, int laps, F1Championship championship, Circuit circuit) : this()
        {
            // No se asigna Id: lo dará EF
            this.Date = date;
            this.Laps = laps;

            // Relaciones a 1
            Championship = championship;
            Circuit = circuit;
        }
    }
}

