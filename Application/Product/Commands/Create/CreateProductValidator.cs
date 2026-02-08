

using FluentValidation;

namespace Application.Product.Commands.Create
{
    internal sealed class CreateProductValidator
       : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

            RuleFor(x => x.Price)
                .GreaterThan(0);
        }
    }
}
