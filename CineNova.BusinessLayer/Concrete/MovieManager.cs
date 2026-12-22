using CineNova.BusinessLayer.Abstract;
using CineNova.DataAccessLayer.Abstract;
using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.BusinessLayer.Concrete
{
    public class MovieManager : IMovieService
    {
        private readonly IMovieDal _movieDal;

        public MovieManager(IMovieDal movieDal)
        {
            _movieDal = movieDal;
        }

        public void TCreate(Movie entity)
        {
            _movieDal.Create(entity);
        }

        public void TDelete(int id)
        {
            _movieDal.Delete(id);
        }

        public List<Movie> TGetAll()
        {
            return _movieDal.GetAll();
        }

        public Movie TGetById(int id)
        {
            return _movieDal.GetById(id);
        }

        public void TUpdate(Movie entity)
        {
            _movieDal.Update(entity);
        }
    }
}
