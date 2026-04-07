var builder = WebApplication.CreateBuilder(args);

// 1. Leer la cadena de conexión del appsettings.json
string cadenaSql = builder.Configuration.GetConnectionString("CadenaSQL");

// 2. Configurar el servicio de Sesiones (Indispensable para Login)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // La sesión expira en 30 min
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 3. Habilitar el uso de Sesiones en el pipeline
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    // 4. Cambiamos el inicio para que lo primero que veas sea el Login
    pattern: "{controller=Acceso}/{action=Login}/{id?}");

app.Run();
