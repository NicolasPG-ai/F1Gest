
using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // Obtener los participantes de una carrera
        public IEnumerable<Participation> GetRaceParticipants(int raceId)
        {
            Race race = dal.GetById<Race>(raceId);

            if (race == null)
                throw new ServiceException(
                    "La carrera indicada no existe.");

            return race.Participations
                .OrderBy(p => p.Contract.Driver.Name)
                .ToList();
        }
        // CU4 - Añadir evento
        public Event AddEvent(int raceId, string description,
            int lap, DateTime timeStamp,
            IncidentType incidentType,
            IEnumerable<int> participationIds)
        {
            // 1. Comprobar que la carrera existe
            Race race = dal.GetById<Race>(raceId);

            if (race == null)
                throw new ServiceException("La carrera no existe.");

            // 2. Validar los datos del evento
            if (string.IsNullOrWhiteSpace(description))
                throw new ServiceException(
                    "La descripción no puede estar vacía.");

            if (lap < 0 || lap > race.Laps)
                throw new ServiceException(
                    "El número de vuelta no es válido.");

            if (!Enum.IsDefined(typeof(IncidentType), incidentType))
                throw new ServiceException(
                    "El tipo de incidente no es válido.");

            // 3. Comprobar los participantes seleccionados
            if (participationIds == null)
                throw new ServiceException(
                    "Debe seleccionar al menos un piloto.");

            List<int> ids = participationIds.Distinct().ToList();

            if (ids.Count == 0)
                throw new ServiceException(
                    "Debe seleccionar al menos un piloto.");

            List<Participation> participants =
                new List<Participation>();

            foreach (int id in ids)
            {
                Participation participant =
                    dal.GetById<Participation>(id);

                if (participant == null)
                    throw new ServiceException(
                        "La participación no existe.");

                if (participant.Race == null ||
                    participant.Race.Id != raceId)
                    throw new ServiceException(
                        "El piloto no participa en esta carrera.");

                participants.Add(participant);
            }

            // 4. Crear el evento correspondiente
            Event newEvent;

            if (incidentType == IncidentType.None)
            {
                newEvent = new Event(
                    description.Trim(), lap, timeStamp, race);
            }
            else
            {
                newEvent = new Noted(
                    description.Trim(), lap, timeStamp,
                    incidentType, race, UnderInvestigation.None);
            }

            // 5. Asociar los participantes
            foreach (Participation participant in participants)
            {
                newEvent.AddParticipant(participant);
            }

            // 6. Guardar en la base de datos
            dal.Insert<Event>(newEvent);
            dal.Commit();

            return newEvent;
        }

        // CU5 - Revisar evento
        public void ReviewEvent(int notedEventId,
            UnderInvestigation decision)
        {
            
            Noted notedEvent = dal.GetById<Event>(notedEventId) as Noted;

            if (notedEvent == null)
            {
                throw new ServiceException(
                    $"El evento anotado con ID {notedEventId} no existe.");
            }

            
            notedEvent.Review(decision);

            
            dal.Commit();
        }

        // CU5 - Obtener eventos pendientes de revisión
        public IEnumerable<Noted> GetPendingReviewEvents(int raceId)
        {
            
            if (!dal.Exists<Race>(raceId))
            {
                throw new ServiceException(
                    "La carrera indicada no existe.");
            }

            
            return dal.GetWhere<Noted>(e =>
                    e.Race.Id == raceId &&
                    e.Investigated == UnderInvestigation.None)
                .OrderBy(e => e.TimeStamp)
                .ToList();
        }
    }
}
