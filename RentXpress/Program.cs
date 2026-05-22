using Microsoft.EntityFrameworkCore;
using RentXpress.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection")));

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<RentXpressContext>();
builder.Services.AddSession();

var app = builder.Build();

app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts .
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
// Après app.UseAuthorization();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Supprimer anciens admins
    var oldAdmins = context.Utilisateurs.Where(u => u.Email == "admin@rentxpress.com").ToList();
    context.Utilisateurs.RemoveRange(oldAdmins);

    // Créer nouvel admin
    var admin = new Utilisateur
    {
        Nom = "Administrateur",
        Email = "admin@rentxpress.com",
        MotDePasse = BCrypt.Net.BCrypt.HashPassword("admin123"),
        Telephone = "+33123456789",
        Role = "Admin"
    };

    context.Utilisateurs.Add(admin);
    context.SaveChanges();

    Console.WriteLine("✅ Admin créé au démarrage !");
}

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run(); 