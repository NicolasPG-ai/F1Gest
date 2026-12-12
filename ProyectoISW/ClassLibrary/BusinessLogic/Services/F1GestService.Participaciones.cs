
using F1Gest.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // CU3 - Inscribir o quitar piloto de una carrera
        public void SetRaceRegistration(int raceId,
            string driverCode, bool register)
        {
            Race race = dal.GetById<Race>(raceId);
            if (race == null)
                throw new ServiceException("La carrera no existe.");

            Driver driver = dal.GetById<Driver>(driverCode);
            if (driver == null)
                throw new ServiceException("El piloto no existe.");

            if (register)
            {
                Participation participation = race.AddParticipation(driver);
                dal.Insert<Participation>(participation);
            }
            else
            {
                Participation participation = race.RemoveParticipation(driver);
                dal.Delete<Participation>(participation);
            }

            dal.Commit();
        }

        // Obtener las carreras previstas
        public IEnumerable<Race> GetScheduledRaces()
        {
            DateTime today = DateTime.Today;

            return dal.GetWhere<Race>(r => r.Date >= today)
                .OrderBy(r => r.Date)
                .ToList();
        }

        // Obtener los pilotos inscritos en una carrera
        public IEnumerable<Driver> GetRegisteredDrivers(int raceId)
        {
            Race race = dal.GetById<Race>(raceId);

            if (race == null)
                throw new ServiceException("La carrera no existe.");

            return race.Participations
                .Select(p => p.Contract.Driver)
                .OrderBy(d => d.Name)
                .ToList();
        }

        // Obtener los pilotos que pueden inscribirse
        public IEnumerable<Driver> GetEligibleDrivers(int raceId)
        {
            Race race = dal.GetById<Race>(raceId);

            if (race == null)
                throw new ServiceException("La carrera no existe.");

            return dal.GetAll<Driver>()
                .Where(d => race.CanRegister(d))
                .OrderBy(d => d.Name)
                .ToList();
        }
    }
}
