using HeThongBaoDuongOTO_LVH1.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Đọc chuỗi kết nối từ file KetNoiSQL.json (và appsettings.json)
builder.Configuration.AddJsonFile("KetNoiSQL.json", optional: true, reloadOnChange: true);

// 2. Kết nối tới SQL Server QuanLiGaraOto
builder.Services.AddDbContext<QuanLiGaraDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Cấu hình CORS cho phép gọi API linh hoạt
builder.Services.AddCors(options =>
{
    options.AddPolicy("ChoPhepFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 4. Đăng ký MVC Controllers kèm Razor Views và API Explorer / Swagger
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 5. Cấu hình HTTP Pipeline chuẩn ASP.NET Core MVC
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();

app.UseCors("ChoPhepFrontend");
app.UseAuthorization();

// 6. Định tuyến API Controllers ([Route("api/...")]) và MVC Default Route
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
