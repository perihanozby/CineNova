using CineNova.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.BusinessLayer.ValidationRules
{
    public class SeriesValidator : AbstractValidator<Series>
    {
        public SeriesValidator()
        {
            RuleFor(x => x.SeriesName)
                .NotEmpty().WithMessage("Dizi adını boş geçmeyiniz")
                .MinimumLength(3).WithMessage("en az 3 karakter giriniz")
                .MaximumLength(50).WithMessage("lütfen en fazla 50 karakter veri girişi yapınız");
        }
    }
}
