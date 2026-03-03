using Microsoft.EntityFrameworkCore;
using ProyectoMedicoBLL;
using ProyectoMedicoBLL.Servicios.Categoria;
using ProyectoMedicoBLL.Servicios.Producto;
using ProyectoMedicoDAL.Data;
using ProyectoMedicoDAL.Repositorios.Generico;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICategoriaServicio, CategoriaServicio>();
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();
builder.Services.AddScoped(typeof(IRepositorioGenerico<>), typeof(RepositorioGenerico<>));

builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

// ✅ DbContext BURADA olmalı (Build'ten önce)
builder.Services.AddDbContext<ProyectoMedicoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();