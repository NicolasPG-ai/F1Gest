
using System;
using System.Collections.Generic;
using System.Linq;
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

            Race race = dal.GetById<Race>(raceId);
            if (race == null)
            {
                throw new ServiceException($"La carrera con ID {raceId} no existe.");
            }


            if (participationIds == null || !participationIds.Any())
            {
                throw new ServiceException("Debe seleccionar al menos un piloto/participación involucrado.");
            }


            List<Participation> involvedParticipations = new List<Participation>();
            foreach (int partId in participationIds)
            {
                Participation part = dal.GetById<Participation>(partId);
                if (part == null)
                {
                    throw new ServiceException($"La participación con ID {partId} no existe.");
                }
                if (part.Race == null || part.Race.Id != raceId)
                {
                    throw new ServiceException($"La participación con ID {partId} no pertenece a la carrera indicada.");
                }
                involvedParticipations.Add(part);
            }


            Event newEvent;
            if (incidentType == IncidentType.None)
            {
                newEvent = new Event(description, lap, timeStamp, race);
            }
            else
            {
                newEvent = new Noted(description, lap, timeStamp, incidentType, race);
            }


            foreach (Participation part in involvedParticipations)
            {
                newEvent.InvolvedParticipants.Add(part);
            }


            dal.Insert(newEvent);
            dal.Commit();

            return newEvent;
        }

        // CU5 - Revisar evento
        public void ReviewEvent(int notedEventId,
            UnderInvestigation decision)
        {

            Noted notedEvent = dal.GetById<Noted>(notedEventId);
            if (notedEvent == null)
            {
                throw new ServiceException($"El evento anotado con ID {notedEventId} no existe.");
            }


            if (decision == UnderInvestigation.None)
            {
                throw new ServiceException("La decisión de revisión debe ser 'Yes' o 'NotNecessary'.");
            }


            notedEvent.Investigated = decision;
            dal.Commit();
        }
    }
}
