using FluentValidation;
using TheLibraryNacional.Domain.Entities.Autores;

namespace TheLibraryNacional.Service.Validators;

public class AutorValidator : AbstractValidator<Autor>
{
    public AutorValidator()
    {
        RuleFor(a => a.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .Length(2, 100).WithMessage("El nombre debe tener entre 2 y 100 caracteres.");

        RuleFor(a => a.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son obligatorios.")
            .Length(2, 100).WithMessage("Los apellidos deben tener entre 2 y 100 caracteres.");
    }
}