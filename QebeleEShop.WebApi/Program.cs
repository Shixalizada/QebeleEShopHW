using Microsoft.EntityFrameworkCore;
using QebeleEShop.Application;
using QebeleEShop.DAL.Context;
using QebeleEShop.DAL.UnitOfWork;
using QebeleEShop.Repository.Common;
using QebeleEShop.WebApi.Infrastructure.Security;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml")));
builder.Services.AddApplication();
builder.Services.AddDbContext<ShopDbContext>(optionsAction =>
{
    optionsAction.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IUnitOfWork, SqlUnitOfWork>(serviceProvider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    var context = serviceProvider.GetRequiredService<ShopDbContext>();
    return new SqlUnitOfWork(connectionString, context);
});
builder.Services.AddAuthenticationDependency(builder.Configuration);



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
