using HelloApi.Data;
using HelloApi.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Crée les tables au démarrage si la base est vide
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (app.Environment.IsDevelopment())
        DonneesDemo.Ajouter(db);
}

app.MapGet("/", () => "Hello World");
app.MapEtudiants();
app.MapMatieres();
app.MapNotes();
app.MapResultats();

app.Run();
