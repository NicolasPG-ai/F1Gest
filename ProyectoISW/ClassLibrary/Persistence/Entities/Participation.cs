using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Participation
    {
        //Atributos
        [Key]
        public int Id { get; set; }
        public int FinalRacePosition { get; set; }
        public DateTime? RaceTime { get; set; }
        public ResultStatus Status { get; set; }
        public int Points { get; set; }
        //Objetos
        [Required]
        public virtual Race Race { get; set; }
        [Required]
        public virtual Contract Contract { get; set; }
        public virtual ICollection<Event> Events { get; set; }
        public virtual ICollection<Penalty> Penalties { get; set; }
    }
}

