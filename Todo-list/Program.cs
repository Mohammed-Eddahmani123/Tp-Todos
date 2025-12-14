using Todo_list.Filters;
using Todo_list.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddHttpContextAccessor();    // Register de ce service permet d'injecter IHttpContextAccessor dans les services
builder.Services.AddDistributedMemoryCache(); // Utilisation de la memoire du serveur pour stocker les donnees de session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICookieService, CookieService>();
builder.Services.AddScoped<IThemeService, ThemeService>();


builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ThemeFilter>();
});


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

app.UseSession(); //Verifier la presence de cookie de session ID dans la requete entrante
//si present, recup les donnees de session associees a cet ID et les charge en memoire pour la duree de la requete
//si absent, creer une nouvelle session et envoyer un cookie de session ID dans la reponse
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todo}/{action=Index}/{id?}");

app.Run();