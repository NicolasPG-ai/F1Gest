using System;
using System.Collections.Generic;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public interface IF1GestService
    {

        // Borrar todos los datos de la BD
        void RemoveAllData();

        // Guardar los cambios pendientes en la BD
        void Commit();

        // Crear los datos iniciales del sistema
        void DBInitialization();

        // CU1 - Pablo: Nuevo piloto
        Driver CreateDriver(string code, string name,
            string nationality, int number);

        // CU2 - Pablo: Contratar piloto
        Contract HireDriver(string driverCode, string teamName,
            DateTime start, DateTime endContract, DriverRole role);

        IEnumerable<Team> GetAllTeams();
        IEnumerable<Driver> GetFreeDriversToday();

        // CU3 - Luis: Inscribir o quitar piloto
        void SetRaceRegistration(int raceId,
            string driverCode, bool register);
        IEnumerable<Race> GetScheduledRaces();
        IEnumerable<Driver> GetRegisteredDrivers(int raceId);
        IEnumerable<Driver> GetEligibleDrivers(int raceId);

        // CU4 - Airam: Añadir evento
        Event AddEvent(int raceId, string description,
            int lap, DateTime timeStamp,
            IncidentType incidentType,
            IEnumerable<int> participationIds);

        IEnumerable<Participation> GetRaceParticipants(int raceId);

        // CU5 - Airam: Revisar evento
        void ReviewEvent(int notedEventId,
        UnderInvestigation decision);

        IEnumerable<Noted> GetPendingReviewEvents(int raceId);

        // CU6 - Nico: Investigar evento
        Penalty InvestigateEvent(int notedEventId,
            int participationId, bool sanctionRequired,
            PenaltyApplication application, PenaltyType type);

        // CU7 - Nico: Castigar evento
        Penalty PunishEvent(int notedEventId,
            int participationId, PenaltyApplication application,
            PenaltyType type);

        // CU8 - Marcos: Listar sanciones de una carrera
        IEnumerable<Penalty> GetRacePenalties(int raceId);

        // Consultas auxiliares para CU6 y CU7
        IEnumerable<Race> GetAllRaces();
        IEnumerable<Noted> GetPendingInvestigatedEvents(int raceId);
    }
}