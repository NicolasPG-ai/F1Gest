
using F1Gest.Entities;
using System;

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
    }
}
