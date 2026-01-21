using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PolyDemo.Data;
using PolyDemo.Models;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
     .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Authenticate/Login";
    options.AccessDeniedPath = "/Authenticate/Login";
});

builder.Services.AddAuthorization(options =>
{
    // tạo chính sách cho claim create product
    options.AddPolicy("CreateProductPolicy",
        policy => policy.RequireClaim("CreateProduct"));

    options.AddPolicy("AdminViewProductPolicy",
        policy => policy.RequireClaim("Admin"));

    // dựa vào user đang ĐN lấy ra sản phẩm dựa theo user
    options.AddPolicy("SalesViewOwnProductPolicy", policy =>
     policy.RequireClaim("Sales")
           .RequireAssertion(context =>
           {
               var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
               var product = context.Resource as Product;

               return product != null && product.CreatedBy == userId;
           }));

});


var app = builder.Build();

//GỌI SeedData
using (var scope = app.Services.CreateScope())
{
    await SeedData.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
