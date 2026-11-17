using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Contract
    {
        public Contract()
        {
            Participations = new List<Participation>();
        }

        public Contract(DateTime endContract, DriverRole role, DateTime start, Driver driver, Team team) : this()
        {
            this.EndContract = endContract;
            this.Role = role;
            this.Start = start;

            this.Driver = driver;
            this.Team = team;
        }

        public void ValidateDates()
        {
            if (DateTime.Now < Start || DateTime.Now > EndContract)
            {
                throw new F1Gest.Services.ServiceException("La fecha actual está fuera del periodo del contrato.");
            }
        }
    }
}

