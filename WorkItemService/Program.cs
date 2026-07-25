using Microsoft.EntityFrameworkCore;
using WorkItemService.Data;
using WorkItemService.Interfaces;
using WorkItemService.Repositories;
using WorkItemService.Services;


var builder = WebApplication.CreateBuilder(args);

//configurar sql sertver
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ));
//servicios
 builder.Services.AddScoped<IWorkItemRepository, WorkItemRepository>();
builder.Services.AddScoped<IWorkItemService, WorkItemServiceManager>();
//registramos el servicio
builder.Services.AddScoped<UserApiService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
//se comunica a microservicio de usuario, para obtener lista usuario
builder.Services.AddHttpClient("UserService", client =>
{
    client.BaseAddress = new Uri("https://localhost:7020/");
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
