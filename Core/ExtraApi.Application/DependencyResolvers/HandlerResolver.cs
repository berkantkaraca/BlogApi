using ExtraApi.Application.Behaviors;
using ExtraApi.Application.Mediator.Handlers.Read.CategoryHandlers;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ExtraApi.Application.DependencyResolvers
{
    public static class HandlerResolver
    {
        public static void AddHandlerService(this IServiceCollection services)
        {
            services.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(GetCategoryByIdQueryHandler).Assembly));
            
            // FluentValidation - Command Validators
            services.AddValidatorsFromAssembly(typeof(GetCategoryByIdQueryHandler).Assembly);
            
            // Validation Pipeline Behavior
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        }
    }
}
