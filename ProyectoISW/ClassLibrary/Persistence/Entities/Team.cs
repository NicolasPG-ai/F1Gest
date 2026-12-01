using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Team
    {
        [Key]
        public string Name { get; set; }

        [Required]
        public string Headquarter { get; set; }

        [Required]
        public string TeamPrincipal { get; set; }

        public double AnnualBudget { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; }
    }
}