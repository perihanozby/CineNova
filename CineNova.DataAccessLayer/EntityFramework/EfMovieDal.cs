using CineNova.DataAccessLayer.Abstract;
using CineNova.DataAccessLayer.Context;
using CineNova.DataAccessLayer.Repositories;
using CineNova.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.DataAccessLayer.EntityFramework
{
    public class EfMovieDal : GenericRepository<Movie>, IMovieDal
    {
        private readonly MovieContext _context;
        public EfMovieDal(MovieContext context) : base(context)
        {
            _context = context;
        }

        public List<Movie> GetAllMoviesWithCategory()
        {
            var values = _context.Movies.Include(x => x.Category).ToList();
            return values;
        }
    }
}
