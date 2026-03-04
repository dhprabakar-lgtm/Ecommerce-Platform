using CatLog.Api.Data;
using CatLog.Api.Mappings;
using CatLog.Api.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Using InMemory DB as local equivalent of Cosmos DB / non-relational store
builder.Services.AddDbContext<CatLogDbContext>(options =>
    options.UseInMemoryDatabase("CatLogReadStore"));

builder.Services.AddScoped<ICatLogRepository, CatLogRepository>();
builder.Services.AddAutoMapper(typeof(CatLogMappingProfile));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "CatLog (Catalog Read) API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
