
using System;
using F1Gest.Entities;

namespace F1Gest.Services
{
    public partial class F1GestService
    {
        // CU1 - Nuevo piloto
        public Driver CreateDriver(string code, string name,
            string nationality, int number)
        {
            throw new NotImplementedException();
        }

        // CU2 - Contratar piloto
        public Contract HireDriver(string driverCode,
            string teamName, DateTime start,
            DateTime endContract, DriverRole role)
        {
            throw new NotImplementedException();
        }
    }
}
