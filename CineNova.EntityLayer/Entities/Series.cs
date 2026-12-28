using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.EntityLayer.Entities
{
    public class Series
    {
        public int SeriesId { get; set; }
        public string SeriesName{ get; set; }
        public string SeriesDescription { get; set; }
        public int SeasonCount{ get; set; }
        public int TotalEpisodeCount { get; set; }
        public double Rating { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
