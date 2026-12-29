using System.Globalization;//	Gérer les paramètres régionaux : langue, dates, nombres, monnaies...
using Microsoft.AspNetCore.Localization;//Gérer la localisation et la culture des requêtes HTTP
using Microsoft.EntityFrameworkCore;//Utiliser Entity Framework Core
using ECommerceApp.Data;//	Accéder à notre classe ECommerceContext
using ECommerceApp.Services;

//WebApplication : classe qui permet de créer et configurer une application ASP.NET Core.
//CreateBuilder(args) : crée un constructeur d'application
//charge appsettings.json (et appsettings.Development.json),
//prépare le serveur web (Kestrel),
//crée le conteneur d'injection de dépendances.
//builder : variable qui contient ce constructeur.
var builder = WebApplication.CreateBuilder(args);

// ---- 1. SERVICES (avant Build) ----
builder.Services.AddRazorPages();//indique que notre application utilise Razor Pages.

builder.Services.AddDbContext<ECommerceContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ECommerceContext")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CartService>();
/*
« C'est l'injection de dépendances. J'enregistre CartService dans le conteneur, 
et ASP.NET le crée et le fournit à toute classe qui le demande dans son constructeur. 
AddHttpContextAccessor permet au service d'accéder aux cookies. AddScoped crée une instance par requête, comme le DbContext, 
ce qui est nécessaire parce que CartService utilise ce contexte. Je n'écris jamais new CartService(). »
*/


var app = builder.Build();//après cette ligne, on ne peut plus ajouter de services

// ---- 2. PIPELINE (après Build) ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");//si un erreur on se dirige vers la page error au lieur d afficher les details technique a l utilisateur
    app.UseHsts();//communiquer uniquement avec le site en HTTPS
}

app.UseHttpsRedirection();//redirige les requêtes HTTP vers HTTPS

var maroc = new CultureInfo("fr-MA");
maroc.NumberFormat.CurrencySymbol = "DH";

var cultures = new[] { maroc, new CultureInfo("en-US"), new CultureInfo("fr-FR") };

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(maroc),
    SupportedCultures = cultures,
    SupportedUICultures = cultures
};

// Ignorer la langue du navigateur : seule l'adresse (?culture=...) peut changer la région
localizationOptions.RequestCultureProviders.Clear();
localizationOptions.RequestCultureProviders.Add(new QueryStringRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);

//accéder aux fichiers statiques de l'application (images, css, icônes)
app.UseStaticFiles(); //sert les fichiers de wwwroot présents au moment de la requête, comme les images ajoutées par upload. Sans elle, MapStaticAssets ne connaît que les fichiers présents au build.

app.UseRouting();
app.UseAuthorization();//vérifie les droits d'accès. Comme tu n'as pas d'authentification, elle ne fait rien pour l'instant, mais elle fait partie du modèle de départ.

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

//Elle démarre l'application et commence à écouter les requêtes HTTP.
app.Run();

/*
Chaque app.Use... ajoute une étape. 
Une requête passe par les étapes de haut en bas, puis la réponse remonte de bas en haut.
*/