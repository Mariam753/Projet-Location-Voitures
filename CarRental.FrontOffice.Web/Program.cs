using Microsoft.EntityFrameworkCore;
using CarRental.Data.Context;
using CarRental.Data.Repositories;
using CarRental.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<CarRentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<RentalRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<VehicleTypeRepository>();

// Services
// Configuration avec les paramètres SMTP
builder.Services.AddScoped<IEmailService>(provider =>
    new EmailService(
        smtpServer: builder.Configuration["Email:SmtpServer"],
        smtpPort: int.Parse(builder.Configuration["Email:SmtpPort"]),
        fromEmail: builder.Configuration["Email:FromEmail"],
        fromPassword: builder.Configuration["Email:FromPassword"]
    ));
builder.Services.AddScoped<IQRCodeService, QRCodeService>();
builder.Services.AddScoped<IPdfService, PdfService>();

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// HttpContext
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CarRentalDbContext>();
    await DatabaseInitializer.InitializeAsync(context);
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
