using System.Reflection;
using Microsoft.OpenApi.Models;

namespace InterRapidisimo.Api.Configuracion;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerConJwt(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Inter Rapidísimo – API de Envíos",
                Version = "v1",
                Description = "Admisión, liquidación, facturación y consulta de envíos. " +
                              "1) POST /api/auth/login  2) Botón Authorize → pegar el token."
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Pegue solo el token JWT (sin la palabra 'Bearer')."
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });

            var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
            if (File.Exists(xml)) c.IncludeXmlComments(xml);
        });

        return services;
    }
}
