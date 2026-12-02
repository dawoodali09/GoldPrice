using Microsoft.EntityFrameworkCore;
using GoldPrice.Data;
using GoldPrice.Services;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Database Context
builder.Services.AddDbContext<GoldPriceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GoldPriceDb")));

// Add HTTP Client for GoldAPI
builder.Services.AddHttpClient<IGoldApiService, GoldApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// When the app is behind a proxy (Cloudflare, tunneling, load balancer, etc.)
// the original request scheme may be forwarded via headers. Enable forwarded
// headers so UseHttpsRedirection and other middleware see the original scheme
// rather than the proxy->app scheme which can cause redirect loops (ERR_TOO_MANY_REDIRECTS).
var forwardedOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
// In development or when behind unknown proxies, clear the known networks so forwarded headers are accepted.
forwardedOptions.KnownNetworks.Clear();
forwardedOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedOptions);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Gold}/{action=Index}/{id?}");

app.Run();
