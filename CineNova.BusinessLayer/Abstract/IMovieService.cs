using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.BusinessLayer.Abstract
{
    public interface IMovieService : IGenericService<Movie>
    {
        public List<Movie> TGetAllMoviesWithCategory();

    }
}
