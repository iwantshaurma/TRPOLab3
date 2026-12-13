
var builder = WebApplication.CreateBuilder(args);

// Регистрация MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Настройка обработки HTTP-запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Начальная страница приложения
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}"
);

app.Run();
