using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace ExtraApi.WebApi.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                await HandleValidationExceptionAsync(context, ex);
            }
            catch (DbUpdateException ex)
            {
                await HandleDbUpdateExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleValidationExceptionAsync(HttpContext context, ValidationException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            var errors = ex.Errors.Select(e => new
            {
                Field = e.PropertyName,
                Message = e.ErrorMessage
            });

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Validation hatası",
                Errors = errors
            };

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }

        private static async Task HandleDbUpdateExceptionAsync(HttpContext context, DbUpdateException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Conflict;

            var message = "Veritabanı hatası oluştu.";

            if (ex.InnerException != null)
            {
                var innerMessage = ex.InnerException.Message;

                if (innerMessage.Contains("unique index") || innerMessage.Contains("duplicate key"))
                {
                    message = "Bu değer zaten mevcut. Lütfen farklı bir değer giriniz.";

                    if (innerMessage.Contains("IX_Categories_Name"))
                        message = "Bu kategori adı zaten mevcut. Lütfen farklı bir kategori adı giriniz.";
                    else if (innerMessage.Contains("IX_Tags_Name"))
                        message = "Bu etiket adı zaten mevcut. Lütfen farklı bir etiket adı giriniz.";
                }
            }

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = message
            };

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Beklenmeyen bir hata oluştu."
            };

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
