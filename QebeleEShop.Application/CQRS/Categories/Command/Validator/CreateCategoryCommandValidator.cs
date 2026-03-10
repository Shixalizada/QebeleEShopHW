using FluentValidation;
using QebeleEShop.Application.CQRS.Categories.Command.Request;

namespace QebeleEShop.Application.CQRS.Categories.Validator;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommandRequest>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kateqoriya adı boş qala bilməz.")
            .MinimumLength(3).WithMessage("Kateqoriya adı ən azı 3 simvol olmalıdır.")
            .MaximumLength(50).WithMessage("Kateqoriya adı 50 simvoldan çox ola bilməz.");
    }
}