using FluentValidation;
using Core.Application.DTOs.Material;

namespace Core.Application.Validators.Material;

public class ActualizarMaterialValidator : AbstractValidator<ActualizarMaterialDto>
{
    public ActualizarMaterialValidator()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty()
            .WithMessage("El código del material es obligatorio.")
            .MaximumLength(50)
            .WithMessage("El código no puede superar los 50 caracteres.");

        RuleFor(x => x.Nombre)
            .NotEmpty()
            .WithMessage("El nombre del material es obligatorio.")
            .MaximumLength(100)
            .WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El stock no puede ser negativo.");

        RuleFor(x => x.PrecioUnitario)
            .GreaterThan(0)
            .WithMessage("El precio unitario debe ser mayor que cero.");
    }
}