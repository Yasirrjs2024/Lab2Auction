// Program.cs
using Lab2Auction;
using Lab2Auction.Areas.Identity.Data;
using Lab2Auction.Data;
using Lab2Auction.Persistence;
using Lab2Auction.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AuctionDbContext>(
    options => options.UseMySQL(
        builder.Configuration.GetConnectionString("AuctionDbContextConnection") ??
        throw new InvalidOperationException("Connection string 'AuctionDbContextConnection' not found.")));
    
builder.Services.AddDbContext<UserDbContext>(
    options => options.UseMySQL(
        builder.Configuration.GetConnectionString("UserDbContextConnection")
        ?? throw new InvalidOperationException("Connection string 'UserDbContextConnection' not found.")));

builder.Services.AddDefaultIdentity<AccountUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<UserDbContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Register AutoMapper 
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Register Services and Persistence classes with the dependency injection container
builder.Services.AddScoped<IAuctionService, AuctionService>();
builder.Services.AddScoped<IBidService, BidService>();
builder.Services.AddScoped<IAuctionPersistence, MySqlAuctionPersistence>();
builder.Services.AddScoped<IBidPersistence, MySqlBidPersistence>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();