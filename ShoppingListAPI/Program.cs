using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShoppingListContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShoppingListContext")));
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();
else
    app.UseHttpsRedirection();
app.MapControllers();
app.Run();
