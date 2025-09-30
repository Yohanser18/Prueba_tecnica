using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Prue_AccesoDato.Datos;
using Prue_AccesoDato.Datos.Repositorio;
using Prue_AccesoDato.Datos.Repositorio.IRepositorio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Aqui es donde vamos hacer la seferecia de la conexion la base de datos//
builder.Services.AddDbContext<ApplicationDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnetion")));
//Aqui vamos agragar los servicion//
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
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
    pattern: "{controller=Home}/{action=Index}/{id?}");
//Aqui vamos agregar el servicio de Rotativa//
IWebHostEnvironment emv = app.Environment;
Rotativa.AspNetCore.RotativaConfiguration.Setup(emv.WebRootPath, "../Rotativa/windows" );
app.Run();
