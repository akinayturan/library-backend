
using System.ComponentModel;
using System.Net;
using System.Net.Mail;
using System.Text.Json.Serialization;
using Grosshandel.Services;
using JustAuthenticator;
using JustScheduler;
using Library.Api.Server.Services;
using Library.Services.Extensions;
using Library.Storage;
using Library.Storage.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Tamturk.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthorization()
    .AddJustAuthenticator(_builder => _builder
        .UseSymmetricKey(builder.Configuration["jwt"])
        .UseHandler<AuthenticatorService, Client, user>()
        .SetIssuer("Library")
        .SetAudience("Library Users")
        .SetExpiration(TimeSpan.FromHours(1))
        .Build());

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo {Title = "Housing", Version = "v1"});
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

string smtp_host = builder.Configuration["smtp:server"],
    smtp_port = builder.Configuration["smtp:port"];

if (!int.TryParse(smtp_port, out int _smtp_port))
{
    throw new Exception("SMTP server port is invalid");
}

var smtp_credientals = new NetworkCredential(builder.Configuration["smtp:user"], builder.Configuration["smtp:pass"]);

var timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");
builder.Services
    .AddOutputCache(options =>
    {
        options.DefaultExpirationTimeSpan = TimeSpan.FromDays(2);
    })
    .AddJustScheduler(scheduler =>
    {
        if (builder.Environment.IsDevelopment())
            return;
    })
    .AddScoped(a => new SmtpClient(smtp_host, _smtp_port)
    {
        DeliveryMethod = SmtpDeliveryMethod.Network,
        UseDefaultCredentials = false,
        Credentials = smtp_credientals,
        EnableSsl = true
    })
    .AddServices()
    .AddScoped<MailService>()
    .AddSingleton(new MailAddress(builder.Configuration["smtp:from"]))
    .AddSingleton(builder.Configuration)
    .AddRequestSigning(builder.Configuration["hash"])
    .AddStorage(builder.Configuration["database"])
    .AddCors()
    .AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services
    .AddHealthChecks()
    .AddNpgSql();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

var provider = new FileExtensionContentTypeProvider();

app
    .UsePathBase("/api")
    .UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.All
    })
    .UseCors(policy => policy.SetPreflightMaxAge(TimeSpan.FromMinutes(10)).AllowAnyMethod().AllowAnyOrigin()
        .AllowAnyHeader().WithExposedHeaders("*"))
    .UseSwagger()
    .UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Housing"))
    .UseStaticFiles(new StaticFileOptions()
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "../uploads")),
        RequestPath = new PathString("/uploads"),
        ContentTypeProvider = provider
    })
    .Use(async (context, next) =>
    {
        try
        {
            await next();
        }
        catch (Exception e)
        {
            context.RequestServices.GetRequiredService<ILogger<Program>>()
                .LogError(e, "Error on request.");

            context.Response.StatusCode = e is NotImplementedException ? 404 :
                e is UnauthorizedAccessException || e is SecurityTokenValidationException ? 401 :
                e is ArgumentException ? 400 : 500;
            context.Response.ContentType = "application/json; charset=utf-8";

            string message = "";

            Exception x = e;
            do
            {
                message += x.Message + "\r\n\r\n";
            } while ((x = x.InnerException) != null);

            await context.Response.WriteAsJsonAsync(new
            {
                code = -1,
                message = message[0..^4],
                stacktrace = e.StackTrace
            });
        }
    })
    .UseAuthentication()
    .UseRouting()
    .UseOutputCache()
    .UseAuthorization()
    .UseEndpoints(a =>
    {
        a.MapJustAuthenticator("/token");
        a.MapHealthChecks("/healthz");
        a.MapControllers();
    });

app.Run();