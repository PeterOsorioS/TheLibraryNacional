using FluentValidation;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Validators;
public class LibroVMValidator : AbstractValidator<LibroVM>
{
    public LibroVMValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede superar 200 caracteres.");

        RuleFor(x => x.EditorialId)
            .GreaterThan(0).WithMessage("Debe seleccionar una editorial.");

        RuleFor(x => x.AutoresIds)
            .NotEmpty().WithMessage("Debe seleccionar al menos un autor.");

        RuleFor(x => x.ISBN)
            .GreaterThan(0).WithMessage("El ISBN debe ser un número positivo.");

        RuleFor(x => x.N_Paginas)
            .NotEmpty().WithMessage("Debe ingresar el número de páginas.")
            .Matches(@"^\d+$").WithMessage("El número de páginas debe ser numérico.");

        RuleFor(x => x.Sinopsis)
            .MaximumLength(1000).WithMessage("La sinopsis no puede superar 1000 caracteres.");
    }
}