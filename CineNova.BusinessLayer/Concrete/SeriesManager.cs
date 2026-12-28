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
    public class SeriesManager : ISeriesService
    {
        private readonly ISeriesDal _seriesDal;
        private readonly IValidator<Series> _validator;

        public SeriesManager(ISeriesDal seriesDal, IValidator<Series> validator)
        {
            _seriesDal = seriesDal;
            _validator = validator;
        }

        public void TCreate(Series entity)
        {
            _validator.ValidateAndThrow(entity);
            _seriesDal.Create(entity);
        }

        public void TDelete(int id)
        {
            if (id > 0)
            {
                _seriesDal.Delete(id);
            }
        }

        public List<Series> TGetAll()
        {
            return _seriesDal.GetAll();
        }

        public List<Series> TGetAllSeriesesWithCategory()
        {
            return _seriesDal.GetAllSeriesesWithCategory();
        }

        public Series TGetById(int id)
        {
            return _seriesDal.GetById(id);
        }

        public void TUpdate(Series entity)
        {
            _validator.ValidateAndThrow(entity);
            _seriesDal.Update(entity);
        }
    }
}
