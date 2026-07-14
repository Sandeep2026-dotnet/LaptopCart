using Microsoft.EntityFrameworkCore;
using LaptopCart.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container ( like databases,identity etc)
builder.Services.AddControllersWithViews();

//Register the ApplicationDbContext with the dependency injection container and configure it to use SQL Server with the connection string from the configuration.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("LaptopCartDbConnection"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("LaptopCartDbConnection"))
    ));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles(); // allow serving of css,js and images from wwwroot folder
app.UseHttpsRedirection();
app.UseRouting();  // decide which controller and action to invoke based on the request URL

app.UseAuthorization(); // check if the user is allowed

app.MapStaticAssets();
 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
