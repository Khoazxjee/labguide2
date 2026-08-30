var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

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

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "account",
    pattern: "account",
    defaults: new { controller = "Account", action = "Index" });

app.MapControllerRoute(
    name: "profile",
    pattern: "ho-so-cua-toi/{id:int?}",
    defaults: new { controller = "Account", action = "Profile" });

app.MapControllerRoute(
    name: "products",
    pattern: "san-pham",
    defaults: new { controller = "Product", action = "Index" });

app.MapControllerRoute(
    name: "products-by-category",
    pattern: "san-pham/danh-muc/{categoryId:int}",
    defaults: new { controller = "Product", action = "Index" });

app.MapControllerRoute(
    name: "product-detail",
    pattern: "san-pham/chi-tiet/{id:int}",
    defaults: new { controller = "Product", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
