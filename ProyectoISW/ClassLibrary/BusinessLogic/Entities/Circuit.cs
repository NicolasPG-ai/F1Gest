using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace F1Gest.Entities
{
    public partial class Circuit
    {
        public Circuit()
        {
            Races = new List<Race>();
        }

        public Circuit(string country, double kms, string name) : this()
        {
            Country = country;
            Kms = kms;
            Name = name;
        }
    }
}

