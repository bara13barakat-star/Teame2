using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using ToDoList.Core.Interfaces;
using ToDoList.Core.Interfaces.Services;
using ToDoList.EF;
using ToDoList.EF.Implementations;
using ToDoList.EF.Implementations.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(x=>x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("constr")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITokenSerivce, TokenService>();
builder.Services.AddScoped<IMailSenderService, MailSenderService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddAuthentication().AddJwtBearer(x => {
    x.RequireHttpsMetadata = true;
    x.TokenValidationParameters = new TokenValidationParameters()
    {
        IssuerSigningKey =new SymmetricSecurityKey(Encoding.UTF8.GetBytes( builder.Configuration["Token:IssuerSigningKey"]!)),
        ValidateIssuer=true ,
        ValidIssuer = builder.Configuration["Token:Issuer"]!,
        ValidateLifetime=true,
        ValidateAudience=true,
        ValidAudience = builder.Configuration["Token:Audience"],
        
    };
    x.Events = new JwtBearerEvents()
    {
        OnMessageReceived = x =>
        {
            
            if(x.HttpContext.Request.Cookies.TryGetValue("token", out string? token))
            {
                x.Token = token;
            }
            return Task.CompletedTask;
        }
    };
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseCors(x=>x.AllowAnyHeader().WithOrigins("http://localhost:5173").AllowAnyMethod().AllowCredentials());
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapFallbackToFile("index.html");
app.UseAuthorization();
app.MapControllers();

app.Run();
