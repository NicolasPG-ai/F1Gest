using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        public IEnumerable<Team> GetAllTeams()
        {
            return dal.GetAll<Team>()
                .OrderBy(t => t.Name)
                .ToList();
        }

        public IEnumerable<Driver> GetFreeDriversToday()
        {
            DateTime today = DateTime.Today;

            return dal.GetAll<Driver>()
                .Where(d => d.Contracts == null || !d.Contracts.Any(c => c.Start <= today && c.EndContract >= today))
                .ToList();
        }

        public Driver CreateDriver(string code, string name, string nationality, int number)
        {
            if (dal.GetWhere<Driver>(d => d.Code == code).Any())
                throw new ServiceException("Ya existe un piloto con el código " + code + ".");

            Driver driver = new Driver(code, name, nationality, number);
            dal.Insert(driver);
            dal.Commit();
            return driver;
        }

        public Contract HireDriver(string driverCode, string teamName, DateTime start, DateTime endContract, DriverRole role)
        {
            var team = dal.GetWhere<Team>(t => t.Name == teamName).FirstOrDefault();
            if (team == null)
            {
                throw new ServiceException("El equipo especificado no existe.");
            }

            var driver = dal.GetWhere<Driver>(d => d.Code == driverCode).FirstOrDefault();
            if (driver == null)
            {
                throw new ServiceException("El piloto no existe. Debes crearlo primero.");
            }

            DateTime today = DateTime.Today;
            if (start.Date > today || endContract.Date < today)
            {
                throw new ServiceException("El contrato debe incluir el día de hoy.");
            }

            if (driver.Contracts != null && driver.Contracts.Any(c => c.Start <= today && c.EndContract >= today))
            {
                throw new ServiceException("El piloto ya tiene un contrato en vigor.");
            }

            var contract = new Contract(endContract, role, start, driver, team);
            contract.ValidateDates();

            dal.Insert(contract);
            dal.Commit();

            return contract;
        }
    }
}