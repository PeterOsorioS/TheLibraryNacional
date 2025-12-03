using FluentValidation;
using TheLibraryNacional.Domain.Entities.Editoriales;

namespace TheLibraryNacional.Service.Validators;

public class EditorialValidator : AbstractValidator<Editorial>
{
    public EditorialValidator()
    {
        RuleFor(e => e.Nombre)
            .NotEmpty().WithMessage("El nombre de la editorial es obligatorio.")
            .Length(2, 200).WithMessage("El nombre debe tener entre 2 y 200 caracteres.");

        RuleFor(e => e.Sede)
            .NotEmpty().WithMessage("La sede de la editorial es obligatoria.")
            .Length(2, 150).WithMessage("La sede debe tener entre 2 y 150 caracteres.");
    }
}