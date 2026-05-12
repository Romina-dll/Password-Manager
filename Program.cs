using passwordManager.Repositories;
using passwordManager.Services;

var builder = WebApplication.CreateBuilder(args);

//-- Dependency Injection

builder.Services.AddSingleton<IPasswordEntryRepository, PasswordEntryRepository>();
builder.Services.AddScoped<IPasswordEntryService, PasswordEntryService>();

//-- API & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1" , new(){
        Title = "Password Manager API",
        Version = "v1",
        Description = "Securely store and retrieve user password using Based64 encodeing"
    });
});

//--CORS
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
var app = builder.Build();


//--Middleware Pipline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();

app.Run();