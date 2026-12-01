using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace F1Gest.Entities
{
    public partial class F1Championship
    {
        public F1Championship()
        {
            Races = new List<Race>();
        }

        public F1Championship(string regulation, int year) : this()
        {
            Regulation = regulation;
            Year = year;
        }
    }
}


