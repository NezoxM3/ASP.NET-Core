using MessagesApi.Middleware;
using MessagesApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<MessageStore>();
builder.Services.AddSingleton<SenderStore>();
builder.Services.AddSingleton<TokenService>();

var app = builder.Build();

app.UseMiddleware<UserAuthorizationByTokenMiddleware>();

app.UseMiddleware<FromEmailCheckMiddleware>();

app.MapControllers();

app.Run();
