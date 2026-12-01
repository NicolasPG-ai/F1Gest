using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Driver
    {
        [Key]
        public string Code { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public string Nationality { get; set; }
        public int Number { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; }
    }
}

