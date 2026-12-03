// Crea el constructor de la aplicación y carga la configuración.
var builder = WebApplication.CreateBuilder(args);

// Agrega los servicios necesarios para usar páginas Razor.
builder.Services.AddRazorPages();

// Construye la aplicación con los servicios configurados.
var app = builder.Build();

// En producción, configura el manejo de errores y la seguridad HTTPS.
if (!app.Environment.IsDevelopment())
{
    // Envía los errores no controlados a la página Error.
    app.UseExceptionHandler("/Error");

    // Activa HSTS para indicar al navegador que use HTTPS.
    app.UseHsts();
}

// Redirige las solicitudes HTTP a HTTPS.
app.UseHttpsRedirection();

// Activa el sistema de rutas para localizar las páginas solicitadas.
app.UseRouting();

// Activa el middleware de autorización.
app.UseAuthorization();

// Permite servir archivos estáticos, como CSS, JavaScript e imágenes.
app.MapStaticAssets();

// Registra las páginas Razor y sus archivos estáticos.
app.MapRazorPages()
   .WithStaticAssets();

// Inicia la aplicación y la deja atendiendo solicitudes.
app.Run();