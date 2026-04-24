using Microsoft.EntityFrameworkCore;
using OnlineApptitudeTest.Model;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();
builder.Services.AddDbContext<Db>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
builder.Services.AddSession();


var app = builder.Build();

app.UseSession();

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}"
);


app.Run();
