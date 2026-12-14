using BistPortfoyUygulaması.Services;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IHisseServisi, HisseServisi>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(20); // 20 dk işlem yapılmazsa oturum temizlenir
    o.Cookie.HttpOnly = true; // JavaScript erişimini engeller
    o.Cookie.IsEssential = true; // Çerez onayından bağımsız temel oturum çerezi
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.Use(async (context, next) =>
{
  Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});
app.UseHttpsRedirection();
var desteklenenKulturler = new[] { "tr-TR" };
var kulturAyarlari = new RequestLocalizationOptions()
    .SetDefaultCulture("tr-TR")
    .AddSupportedCultures(desteklenenKulturler)
    .AddSupportedUICultures(desteklenenKulturler);

app.UseRequestLocalization(kulturAyarlari);
app.UseRouting();
app.UseAuthorization();
app.UseSession();
app.MapStaticAssets();
app.MapControllerRoute(
   name: "bistDetay",
    pattern: "bist/{id:int}",
    defaults: new { controller = "Hisse", action = "Detay" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
