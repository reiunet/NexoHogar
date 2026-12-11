using FluentValidation;
using Core.Application.DTOs.Herramienta;

namespace Core.Application.Validators.Herramienta;

public class ActualizarHerramientaValidator : AbstractValidator<ActualizarHerramientaDto>
{
    public ActualizarHerramientaValidator()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty()
            .WithMessage("El código de la herramienta es obligatorio.")
            .MaximumLength(50)
            .WithMessage("El código no puede superar los 50 caracteres.");

        RuleFor(x => x.Nombre)
            .NotEmpty()
            .WithMessage("El nombre de la herramienta es obligatorio.")
            .MaximumLength(100)
            .WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Estado)
            .NotEmpty()
            .WithMessage("El estado de la herramienta es obligatorio.")
            .Must(estado => new[] { "Disponible", "En Uso", "Mantenimiento" }
                .Contains(estado))
            .WithMessage("El estado debe ser Disponible, En Uso o Mantenimiento.");
    }
}