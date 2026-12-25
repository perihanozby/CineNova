using CineNova.BusinessLayer.Abstract;
using CineNova.DataAccessLayer.Abstract;
using CineNova.EntityLayer.Entities;
using FluentValidation;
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
        private readonly IValidator<Movie> _validator;

        

        public MovieManager(IMovieDal movieDal, IValidator<Movie> validator)
        {
            _movieDal = movieDal;
            _validator= validator;
        }

        public void TCreate(Movie entity)
        {
            _validator.ValidateAndThrow(entity);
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

        public List<Movie> TGetAllMoviesWithCategory()
        {
            return _movieDal.GetAllMoviesWithCategory();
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
