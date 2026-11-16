
using System;
using F1Gest.Persistence;

namespace F1Gest.Services
{
    public partial class F1GestService : IF1GestService
    {
        private readonly IDAL dal;

        public F1GestService(IDAL dal)
        {
            this.dal = dal ?? throw new ArgumentNullException(nameof(dal));
        }
    }
}
