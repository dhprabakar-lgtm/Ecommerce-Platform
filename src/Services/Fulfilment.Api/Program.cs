using EventBus;
using Fulfilment.Api.Data;
using Fulfilment.Api.Mappings;
using Fulfilment.Api.Repositories;
using Fulfilment.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FulfilmentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FulfilmentDb")));

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IFulfilmentRepository, FulfilmentRepository>();
builder.Services.AddScoped<IFulfilmentService, FulfilmentService>();
builder.Services.AddAutoMapper(typeof(FulfilmentMappingProfile));
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Fulfilment API", Version = "v1" });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FulfilmentDbContext>(); // change type per service
    db.Database.Migrate(); // will create the DB and apply pending migrations
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
