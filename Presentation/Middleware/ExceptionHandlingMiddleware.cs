using Serilog;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ProvaPub.Application.Exceptions;

namespace ProvaPub.Presentation.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _env;

        public ExceptionHandlingMiddleware(RequestDelegate next, IHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            ProblemDetails pd;
            int statusCode;

            var path = context.Request?.Path.Value ?? "<unknown>";
            var method = context.Request?.Method ?? "<unknown>";

            var logger = Log.ForContext("RequestPath", path).ForContext("RequestMethod", method);

            switch (exception)
            {
                case CannotGenerateUniqueNumberException cex:
                    statusCode = (int)HttpStatusCode.Conflict; // 409
                    pd = new ProblemDetails
                    {
                        Title = "Não foi possível gerar um número único",
                        Detail = cex.Message,
                        Status = statusCode,
                        Instance = path
                    };
                    logger.Warning(cex, "Conflict ao gerar número.");
                    break;

                case ServiceUnavailableException sex:
                    statusCode = (int)HttpStatusCode.ServiceUnavailable; // 503
                    pd = new ProblemDetails
                    {
                        Title = "Serviço indisponível",
                        Detail = sex.Message,
                        Status = statusCode,
                        Instance = path
                    };
                    logger.Error(sex, "Serviço indisponível ao processar requisição.");
                    break;

                case ApplicationServiceException aex:
                    statusCode = (int)HttpStatusCode.InternalServerError; // 500
                    pd = new ProblemDetails
                    {
                        Title = "Erro na aplicação",
                        Detail = aex.Message,
                        Status = statusCode,
                        Instance = path
                    };
                    logger.Error(aex, "Erro na aplicação ao processar requisição.");
                    break;

                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    pd = new ProblemDetails
                    {
                        Title = "Erro interno",
                        Detail = _env.IsDevelopment() ? exception.Message : "Ocorreu um erro interno.",
                        Status = statusCode,
                        Instance = path
                    };
                    logger.Error(exception, "Erro interno não tratado.");
                    break;
            }

            if (_env.IsDevelopment())
            {
                pd.Extensions["stackTrace"] = exception.StackTrace;
            }

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = statusCode;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            var payload = JsonSerializer.Serialize(pd, options);

            return context.Response.WriteAsync(payload);
        }
    }
}
