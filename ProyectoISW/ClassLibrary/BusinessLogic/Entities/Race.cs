using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1Gest.Services;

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

        // Contrato del piloto que está en vigor el día de la carrera (o null)
        public Contract ContractInForce(Driver driver)
        {
            return driver.Contracts.FirstOrDefault(c => c.Start <= Date && Date <= c.EndContract);
        }

        public bool HasDriver(Driver driver)
        {
            return Participations.Any(p => p.Contract.Driver.Code == driver.Code);
        }

        public int ParticipantsOf(Team team)
        {
            return Participations.Count(p => p.Contract.Team.Name == team.Name);
        }

        public bool CanRegister(Driver driver)
        {
            Contract contract = ContractInForce(driver);
            return contract != null
                && !HasDriver(driver)
                && ParticipantsOf(contract.Team) < 2;
        }

        public Participation AddParticipation(Driver driver)
        {
            Contract contract = ContractInForce(driver);
            if (contract == null)
                throw new ServiceException("El piloto no tiene contrato en vigor en la fecha de la carrera.");
            if (HasDriver(driver))
                throw new ServiceException("El piloto ya está inscrito en la carrera.");
            if (ParticipantsOf(contract.Team) >= 2)
                throw new ServiceException("El equipo ya ha inscrito a dos pilotos en la carrera.");

            Participation participation = new Participation(contract, this);
            Participations.Add(participation);
            return participation;
        }

        // Quita al piloto de la carrera y devuelve la participación eliminada
        public Participation RemoveParticipation(Driver driver)
        {
            Participation participation = Participations
                .FirstOrDefault(p => p.Contract.Driver.Code == driver.Code);
            if (participation == null)
                throw new ServiceException("El piloto no está inscrito en la carrera.");

            Participations.Remove(participation);
            return participation;
        }
    }
}

