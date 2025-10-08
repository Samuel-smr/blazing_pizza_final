using BlazzingPizza.Shared.Services;
using BlazzingPizza.Web.Components;
using BlazzingPizza.Web.Services;
using BlazingPizza.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddHttpClient(); // boleh tetap
builder.Services.AddDbContext<PizzaStoreContext>(options =>
    options.UseSqlite("Data Source=pizza.db"));

// *** penting untuk API ***
builder.Services.AddControllers();

builder.Services.AddScoped<OrderState>();

var app = builder.Build();

app.MapGet("/specials", async (PizzaStoreContext db) =>
{
    var specials = await db.Specials.ToListAsync();
    return Results.Ok(specials);
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();

// aktifkan route controller
app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BlazzingPizza.Shared._Imports).Assembly);

// DB init
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();
    if (db.Database.EnsureCreated()) SeedData.Initialize(db);
}

app.Run();
