using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.EntityLayer.Entities
{
    public class Actor
    {
        public int ActorId { get; set; }
        public string ActorName { get; set; }
        public string ActorSurname { get; set; }
        public string ActorBiography { get; set; }
        public string ActorImageUrl { get; set; }
        public DateTime? ActorBirthDate { get; set; }
        public DateTime? ActorDeathDate { get; set; }
        public string ActorBirthPlace { get; set; }
        public string ActorNationality { get; set; }
        public bool ActorIsPopular { get; set; }
        public bool ActorStatus { get; set; }

    }
}
