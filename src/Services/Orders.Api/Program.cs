using EventBus;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Mappings;
using Orders.Api.Middleware;
using Orders.Api.Repositories;
using Orders.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Database (EF Core) ---
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDb")));

// --- Repositories ---
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderReadRepository, OrderReadRepository>();

// --- Services ---
builder.Services.AddScoped<IOrderService, OrderService>();

// --- AutoMapper ---
builder.Services.AddAutoMapper(typeof(OrderMappingProfile));

// --- Event Bus ---
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();

// --- Controllers ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Orders API", Version = "v1" });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>(); // change type per service
    db.Database.Migrate(); // will create the DB and apply pending migrations
}

// --- Middleware ---
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
