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
        public string Country { get; set; }
        public double Kms { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Race> Races { get; set; }
    }
}

