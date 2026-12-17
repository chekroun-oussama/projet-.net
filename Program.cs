using HelloApi.Data;
using HelloApi.Endpoints;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Connexion par jeton : POST /login renvoie un jeton à envoyer dans l'en-tête Authorization
builder.Services.AddAuthentication(BearerTokenDefaults.AuthenticationScheme).AddBearerToken();

// Toutes les routes demandent un utilisateur connecté, sauf celles marquées AllowAnonymous
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var app = builder.Build();

// Crée les tables au démarrage si la base est vide
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (app.Environment.IsDevelopment())
        DonneesDemo.Ajouter(db);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "Hello World").AllowAnonymous();
app.MapConnexion();
app.MapEtudiants();
app.MapMatieres();
app.MapNotes();
app.MapResultats();

app.Run();
