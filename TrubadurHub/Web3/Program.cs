using Application.Interfaces;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web3.Components;
using Web3.Services;
using Web3.State;
using Web3.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// EF + Identity
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/login";
    o.AccessDeniedPath = "/login";
});

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// API controllers (login/logout )
builder.Services.AddControllers();

// repos/services 
builder.Services.AddScoped<IGigRepository, EfGigRepository>();
builder.Services.AddScoped<IBookingRepository, EfBookingRepository>();
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<IBookingNotifier, ConsoleBookingNotifier>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();
builder.Services.AddScoped<IStockBroadcaster, StockBroadcaster>();
builder.Services.AddSignalR();
builder.Services.AddScoped<INewsRepository, EfNewsRepository>();


// Kundkorg-state
builder.Services.AddScoped<CartState>();

// HttpClient i layout/components
builder.Services.AddHttpClient();
builder.Services.AddScoped(sp =>                 
{
    var nav = sp.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
});


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();
app.MapHub<StockHub>("/hubs/stock");

// Razor components
app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

await SeedAdminAsync(app.Services);
await SeedProductsAsync(app.Services);
await SeedGigsAsync(app.Services);

app.Run();

static async Task SeedAdminAsync(IServiceProvider sp)
{
    using var scope = sp.CreateScope();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    const string role = "Admin";
    if (!await roles.RoleExistsAsync(role))
        await roles.CreateAsync(new IdentityRole(role));

    const string adminEmail = "admin@local";
    var user = await users.FindByEmailAsync(adminEmail);
    if (user is null)
    {
        user = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await users.CreateAsync(user, "Passw0rd!");
        await users.AddToRoleAsync(user, role);
    }
}
static async Task SeedProductsAsync(IServiceProvider sp)
{
    using var scope = sp.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    
    if (await db.Products.AnyAsync()) return;

    db.Products.AddRange(
        new Domain.Models.Product("T-shirt (svart)", "tshirt-svart", 199m, 25,
            "https://via.placeholder.com/400x300?text=Tshirt+Svart",
            "Mjuk bomull, unisex"),
        new Domain.Models.Product("Affisch A2", "affisch-a2", 99m, 50,
            "https://via.placeholder.com/400x300?text=Affisch+A2",
            "Signeras på förfrågan"),
        new Domain.Models.Product("CD – Live Sessions", "cd-live", 149m, 15,
            "https://via.placeholder.com/400x300?text=CD+Live",
            "Inspelad på Puben 2025")
    );

    await db.SaveChangesAsync();
}

static async Task SeedGigsAsync(IServiceProvider sp)
{
    using var scope = sp.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (await db.Gigs.AnyAsync())
        return;

    var now = DateTime.UtcNow;

    db.Gigs.AddRange(
        new Gig(
            dateUtc: now.AddDays(7),
            venue: "Pub Ankaret",
            city: "Stockholm",
            address: "Storgatan 12",
            description: "Trubadurkväll – fri entré"
        ),
        new Gig(
            dateUtc: now.AddDays(14),
            venue: "Kulturhuset",
            city: "Uppsala",
            address: "Vaksalagatan 1",
            description: "Akustisk konsert"
        ),
        new Gig(
            dateUtc: now.AddDays(30),
            venue: "Sommarfestivalen",
            city: "Visby",
            address: "Hamnområdet",
            description: "Utomhusscen"
        )
    );

    await db.SaveChangesAsync();
}

