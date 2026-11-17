
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace F1Gest.Entities
{
    public partial class F1Championship
    {
        [Required]
        public string Regulation { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Year { get; set; }

        public virtual ICollection<Race> Races { get; set; }
    }
}

