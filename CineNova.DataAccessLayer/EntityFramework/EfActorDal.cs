using CineNova.DataAccessLayer.Abstract;
using CineNova.DataAccessLayer.Context;
using CineNova.DataAccessLayer.Repositories;
using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.DataAccessLayer.EntityFramework
{
    public class EfActorDal : GenericRepository<Actor>, IActorDal
    {
        public EfActorDal(MovieContext context) : base(context)
        {
        }
    }
}
