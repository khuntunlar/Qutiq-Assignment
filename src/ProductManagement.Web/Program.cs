var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ProductManagement.Web.Data.ISqlConnectionFactory, ProductManagement.Web.Data.SqlConnectionFactory>();
builder.Services.AddScoped<ProductManagement.Web.Repositories.IProductRepository, ProductManagement.Web.Repositories.ProductRepository>();
builder.Services.AddScoped<ProductManagement.Web.Services.IProductService, ProductManagement.Web.Services.ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
