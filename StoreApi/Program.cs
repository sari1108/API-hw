using Microsoft.EntityFrameworkCore;
using StoreApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services.AddDbContext<StoreContext>(options =>
//options.UseSqlServer("Server=Srv2\\pupils;DataBase=StoreDataBase2;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;"));
options.UseSqlServer("Server=EllaComputer;DataBase=StoreDataBase2;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
