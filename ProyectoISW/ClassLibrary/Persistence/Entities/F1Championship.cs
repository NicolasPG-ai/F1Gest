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
        public string Regulation { get; set; }
        public int Year { get; set; }

        public virtual ICollection<Race> Races { get; set; }
    }
}

