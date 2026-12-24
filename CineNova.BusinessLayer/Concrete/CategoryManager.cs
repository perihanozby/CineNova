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
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        private readonly IValidator<Category> _validator;

        public CategoryManager(ICategoryDal categoryDal, IValidator<Category> validator)
        {
            _categoryDal = categoryDal;
            _validator = validator;
        }

        public void TCreate(Category entity)
        {
          _validator.ValidateAndThrow(entity);
          _categoryDal.Create(entity);
        }

        public void TDelete(int id)
        {
            if (id > 0)
            {
                _categoryDal.Delete(id);
            }
            else
            {
                throw new Exception("Geçersiz kategori ID'si.");
            }
        }

        public List<Category> TGetAll()
        {
            return _categoryDal.GetAll();
        }

        public Category TGetById(int id)
        {
            return _categoryDal.GetById(id);
        }

        public void TUpdate(Category entity)
        {
            if (entity.CategoryName != null && entity.CategoryName.Length > 2 && entity.Icon != "")
            {
                _categoryDal.Update(entity);
            }
            else
            {
                throw new Exception("Kategori adı ve ikon boş olamaz.");
            }
        }
    }
}
