using System.Reflection;
using FuncionDatosApi3.Services;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Incluir comentarios XML en Swagger (se genera si está habilitado en el .csproj)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// Registrar tu servicio
builder.Services.AddSingleton<IFusionService, FusionService>();

var app = builder.Build();

// Configuración del pipeline
if (app.Environment.IsDevelopment())
{
    // Swagger solo en /swagger/index.html
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// IMPORTANTE: Habilitar archivos estáticos (wwwroot)
app.UseStaticFiles();

app.UseAuthorization();

// IMPORTANTE: Mapear controladores
app.MapControllers();

// IMPORTANTE: Servir index.html como página por defecto
app.MapFallbackToFile("index.html");

app.Run();