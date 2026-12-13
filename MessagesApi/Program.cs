using System.Reflection;
using AutoMapper;
using MessagesApi.Middleware;
using MessagesApi.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<MessageStore>();
builder.Services.AddSingleton<SenderStore>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<OrderStore>();
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Messages API",
        Version = "v1",
        Description = "API для повідомлень: перегляд, відправка (за токеном) і видалення."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        In = ParameterLocation.Header,
        Description = "Токен, отриманий через /api/auth/register або /api/auth/token. " +
                      "Потрібен лише для POST /api/messages."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<IMapper>()
        .ConfigurationProvider.AssertConfigurationIsValid();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<UserAuthorizationByTokenMiddleware>();

app.UseMiddleware<FromEmailCheckMiddleware>();

app.MapControllers();

app.Run();
