using Microsoft.EntityFrameworkCore;
using SeguiminetoContenedores.Infrastructure.Persistencia;
using SeguiminetoContenedores.Infrastructure.Repositorio;
using SeguimientoContenedores.Application.Repositorios;
using SeguimientoContenedores.Application.Servicios;
using System;





var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();

//inyectar el DbContext con la cadena de conexión
builder.Services.AddDbContext<SeguimientoContenedoresDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Cadena")));

//inyectar el repositorio de contenedores
builder.Services.AddScoped<IContenedorReposiorio, ContenedorRepository>();
builder.Services.AddScoped<IContenedorServicio, ContenedorServicio>();
builder.Services.AddScoped<ISubprocesoContenedorRepositorio, SubProcesoContenedorRepositorio>();
builder.Services.AddScoped<ISubProcesoContenedorServicio, SubProcesoContenedorServicio>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Contenedor}/{action=Index}/{id?}");

app.Run();
