using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLibraryNacional.Service.Implementations.Service;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.Validators;

namespace TheLibraryNacional.Service
{
    public static class DependecyInjection
    {
        private static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IAutorService, AutorService>();
            services.AddScoped<ILibroService, LibroService>();
            services.AddScoped<IEditorialService, EditorialService>();
            services.AddScoped<IHomeService, HomeService>();
            services.AddScoped<ILibroVMService, LibroVMService>();
            services.AddScoped<IAuditoriaService, AuditoriaService>();
            return services;
        }
        private static IServiceCollection AddFluentValidation(this IServiceCollection services)
        {
            #region Fluent validation
            services.AddValidatorsFromAssemblyContaining<LibroVMValidator>();
            services.AddValidatorsFromAssemblyContaining<AutorValidator>();
            services.AddValidatorsFromAssemblyContaining<EditorialValidator>();
            #endregion

            return services;
        }
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddBusinessServices();
            services.AddFluentValidation();
            return services;
        }
    }
}