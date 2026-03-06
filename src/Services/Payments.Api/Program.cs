using EventBus;
using Microsoft.EntityFrameworkCore;
using Payments.Api.Data;
using Payments.Api.Mappings;
using Payments.Api.Repositories;
using Payments.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDb")));

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddAutoMapper(typeof(PaymentMappingProfile));
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Payments API", Version = "v1" });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>(); // change type per service
    db.Database.Migrate(); // will create the DB and apply pending migrations
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
