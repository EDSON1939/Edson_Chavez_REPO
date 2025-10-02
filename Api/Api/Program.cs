using Microsoft.EntityFrameworkCore;
using Api_Bi.Shared;
using Npgsql;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("ng", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddDbContext<BancoDbContext>(opts =>
{
    var cs = builder.Configuration.GetConnectionString("BancoDB");
    opts.UseNpgsql(cs, npgsql =>{});

});


builder.Services.AddApiBi();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BancoDbContext>();
    db.Database.Migrate();
}

app.UseCors("ng"); 
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();