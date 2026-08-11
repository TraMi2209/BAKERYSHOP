using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebBanDoNgotV3.Models;
using WebBanDoNgotV3.Services.Patterns.Repository;
using WebBanDoNgotV3.Services.Patterns.Adapter;
using WebBanDoNgotV3.Services.Patterns.Observer;
using WebBanDoNgotV3.Services.Patterns.Facade;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Cho phép AJAX gửi CSRF token qua header "RequestVerificationToken"
builder.Services.AddAntiforgery(options => {
    options.HeaderName = "RequestVerificationToken";
});

// Thêm dịch vụ Memory Caching (để giảm thiểu tải Database)
builder.Services.AddMemoryCache();

// Thêm cấu hình cho Blazor Server
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpContextAccessor();

// Thêm CartStateService để giao tiếp component
builder.Services.AddScoped<WebBanDoNgotV3.Services.CartStateService>();

// Đăng ký các Design Patterns (Repository, Unit of Work, Adapter)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPaymentGatewayAdapter, SePayWebhookAdapter>();

// Đăng ký Observer Pattern (OrderSubject + các Observer)
builder.Services.AddScoped<OrderSubject>(provider =>
{
    var subject = new OrderSubject();
    var context = provider.GetRequiredService<BakeryShopContext>();
    subject.Attach(new NotificationObserver(context)); // Observer 1: Ghi thông báo vào DB
    subject.Attach(new LoggingObserver());              // Observer 2: Ghi log qua Singleton
    return subject;
});

// Đăng ký Facade Pattern (CheckoutFacade)
builder.Services.AddScoped<CheckoutFacade>();

// Đăng ký DbContext cho MVC Controllers (WebhookController, GioHangController, ...)
builder.Services.AddDbContext<BakeryShopContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BakeryContext")));

// Đăng ký Factory để dùng cho Blazor Server (tránh lỗi Concurrency)
builder.Services.AddDbContextFactory<BakeryShopContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BakeryContext")),
    ServiceLifetime.Scoped);

// Đăng ký dịch vụ Authentication (Xác thực) bằng Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Nếu chưa đăng nhập thì tự chuyển về trang này
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Chuyển hướng các trang lỗi (ví dụ 404/500) sang giao diện chuẩn của Home/Error?statusCode={0}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

// Tắt UseHttpsRedirection để tránh lỗi 307 Temporary Redirect khi gọi Webhook qua HTTP trên VPS chưa cài SSL
// app.UseHttpsRedirection();
// Dùng UseStaticFiles thay cho MapStaticAssets để tương thích tốt nhất với thư mục wwwroot
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapBlazorHub();
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();