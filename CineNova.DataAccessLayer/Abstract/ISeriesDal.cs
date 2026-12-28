using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.DataAccessLayer.Abstract
{
    public interface ISeriesDal:IGenericDal<Series>
    {
        List<Series> GetAllSeriesesWithCategory();
    }
}
