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
    public class EfSeriesDal : GenericRepository<Series>, ISeriesDal
    {
        private readonly MovieContext _context;
        public EfSeriesDal(MovieContext context) : base(context)
        {
            _context = context;
        }

        public List<Series> GetAllSeriesesWithCategory()
        {
            return _context.Serieses.Include(x => x.Category).ToList();
        }
    }
}
