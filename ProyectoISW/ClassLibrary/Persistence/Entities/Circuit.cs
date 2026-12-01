using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Circuit
    {
        [Required]
        public string Country { get; set; }

        public double Kms { get; set; }

        [Key]
        public string Name { get; set; }

        public virtual ICollection<Race> Races { get; set; }
    }
}

