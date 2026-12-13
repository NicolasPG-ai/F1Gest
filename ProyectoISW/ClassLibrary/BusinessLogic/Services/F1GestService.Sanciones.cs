
using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // CU6 - Investigar evento
        // CU6 - Investigar evento
        public Penalty InvestigateEvent(int notedEventId,
            int participationId, bool sanctionRequired,
            PenaltyApplication application, PenaltyType type)
        {
            // Si merece castigo, se invoca el CU7
            if (sanctionRequired)
            {
                return PunishEvent(
                    notedEventId,
                    participationId,
                    application,
                    type);
            }

            Noted notedEvent =
                ValidateAndGetNotedEvent(notedEventId);

            // Obtener una participación asociada al evento
            Participation participation = notedEvent
                .InvolvedParticipants
                .OrderBy(p => p.Id)
                .FirstOrDefault();

            if (participation == null)
            {
                throw new ServiceException(
                    "El evento no tiene participantes asociados.");
            }

            // Crear una resolución sin castigo
            Penalty noActionPenalty = new Penalty(
                PenaltyApplication.None,
                PenaltyType.NoFurtherAction,
                notedEvent,
                participation
            );

            notedEvent.Penalty = noActionPenalty;

            try
            {
                dal.Insert<Penalty>(noActionPenalty);
                dal.Commit();
            }
            catch (Exception ex)
            {
                notedEvent.Penalty = null;
                dal.Rollback();

                throw new ServiceException(
                    "No se ha podido resolver la investigación: "
                    + ex.Message);
            }

            return noActionPenalty;
        }

        // CU7 - Castigar evento
        public Penalty PunishEvent(int notedEventId,
            int participationId,
            PenaltyApplication application, PenaltyType type)
        {
            Noted notedEvent = ValidateAndGetNotedEvent(notedEventId);

            if (type == PenaltyType.NoFurtherAction || application == PenaltyApplication.None)
            {
                throw new ServiceException("Para castigar un evento se debe especificar un tipo de sanción y una aplicación válida (Driver o Team).");
            }

            Participation participation = dal.GetById<Participation>(participationId);
            if (participation == null)
            {
                throw new ServiceException($"No existe ninguna participación con Id {participationId}.");
            }

            if (!notedEvent.InvolvesParticipation(participationId))
            {
                throw new ServiceException("El piloto seleccionado no está involucrado en el evento anotado.");
            }

            Penalty penalty = new Penalty(
                application,
                type,
                notedEvent,
                participation
            );

            notedEvent.Penalty = penalty;
            if (participation.Penalties != null)
            {
                participation.Penalties.Add(penalty);
            }

            dal.Insert<Penalty>(penalty);
            dal.Commit();

            return penalty;
        }

        // Método auxiliar privado para validar las precondiciones del evento anotado
        private Noted ValidateAndGetNotedEvent(int notedEventId)
        {
            Noted notedEvent = dal.GetById<Noted>(notedEventId);
            if (notedEvent == null)
            {
                throw new ServiceException($"No se ha encontrado el evento anotado con Id {notedEventId}.");
            }

            if (notedEvent.Investigated != UnderInvestigation.Yes)
            {
                throw new ServiceException("El evento debe haber sido marcado como investigado ('Yes') antes de resolverlo o sancionarlo.");
            }

            if (!notedEvent.IsPendingSanction())
            {
                throw new ServiceException("Este evento ya tiene una resolución o sanción registrada.");
            }

            return notedEvent;
        }

        public IEnumerable<Race> GetAllRaces()
        {
            return dal.GetAll<Race>().OrderBy(r => r.Date).ToList();
        }

        public IEnumerable<Noted> GetPendingInvestigatedEvents(int raceId)
        {
            if (!dal.Exists<Race>(raceId))
            {
                throw new ServiceException("La carrera indicada no existe.");
            }

            return dal.GetWhere<Noted>(e =>
                    e.Race.Id == raceId &&
                    e.Investigated == UnderInvestigation.Yes &&
                    e.Penalty == null)
                .OrderBy(e => e.TimeStamp)
                .ToList();
        }
    }
}

