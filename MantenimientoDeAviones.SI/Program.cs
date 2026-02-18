using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MantenimientoDeAviones.DA.DBContexto>(options =>
    options.UseInMemoryDatabase("AvionesDB"));

builder.Services.AddScoped<MantenimientoDeAviones.BL.IAvionRepository, MantenimientoDeAviones.DA.AvionRepository>();
builder.Services.AddScoped<MantenimientoDeAviones.BL.IAdministradorDeAviones, MantenimientoDeAviones.BL.AdministradorDeAviones>();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
