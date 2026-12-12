using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace F1Gest.Entities
{
    public partial class Event
    {
        // Constructor sin parámetros: inicializa colecciones
        public Event()
        {      
            InvolvedParticipants = new List<Participation>();
        }

        // Constructor con parámetros
        public Event(string description, int lap, DateTime timeStamp, Race race) : this()
        {
            this.Description = description;
            this.Lap = lap;
            this.TimeStamp = timeStamp;
            this.Race = race;
        }

        public void AddParticipant(Participation aParticipation)
        {
            if (InvolvedParticipants == null)
            {
                InvolvedParticipants = new List<Participation>();
            }

            if (aParticipation != null &&
                !InvolvedParticipants.Contains(aParticipation))
            {
                InvolvedParticipants.Add(aParticipation);
            }
        }
    }
}