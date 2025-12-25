
using ExtraApi.Application.DependencyResolvers;
using ExtraApi.Persistence.DependencyResolvers;
using ExtraApi.Validators.DependencyResolvers;
using ExtraApi.WebApi.Middlewares;

namespace ExtraApi.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddHandlerService();
            builder.Services.AddMapperService();
            builder.Services.AddDbContextServices();
            builder.Services.AddRepositoryServices();
            builder.Services.AddValidatorServices(); // RequestModel Validators (API sınırı)

            builder.Services.AddCors();

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlerMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            app.MapControllers();

            app.Run();
        }
    }
}
