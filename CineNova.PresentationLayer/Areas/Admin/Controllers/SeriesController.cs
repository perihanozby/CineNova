using CineNova.BusinessLayer.Abstract;
using CineNova.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineNova.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SeriesController : Controller
    {
        private readonly ISeriesService _seriesService;
        private readonly ICategoryService _categoryService;

        public SeriesController(ISeriesService seriesService, ICategoryService categoryService)
        {
            _seriesService = seriesService;
            _categoryService = categoryService;
        }

        public IActionResult SeriesList()
        {
            var values = _seriesService.TGetAllSeriesesWithCategory();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSeries()
        {
            ViewBag.Categories=_categoryService.TGetAll().Where(x=>x.IsActive)
                .OrderBy(x=> x.CategoryName).Select(x=>new SelectListItem
                {
                    Text=x.CategoryName,
                    Value=x.CategoryId.ToString()
                }).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult CreateSeries(Series series)
        {
            _seriesService.TCreate(series);
            return RedirectToAction("SeriesList");
        }

        public IActionResult DeleteSeries(int id)
        {
            _seriesService.TDelete(id);
            return RedirectToAction("SeriesList");

        }

        [HttpGet]
        public IActionResult UpdateSeries(int id)
        {
            ViewBag.Categories = _categoryService.TGetAll().Where(x => x.IsActive)
                .OrderBy(x => x.CategoryName).Select(x => new SelectListItem
                {
                    Text = x.CategoryName,
                    Value = x.CategoryId.ToString()
                }).ToList();
            var value=_seriesService.TGetById(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateSeries(Series series)
        {
            _seriesService.TUpdate(series);
            return RedirectToAction("SeriesList");
        }


    }
}
