using Microsoft.EntityFrameworkCore;
using MusicalApi.Data;

var builder = WebApplication.CreateBuilder(args);


// Add DbContext Service
builder.Services.AddDbContext<ApiDbContext>(option => option.UseMySQL(
    @"Server=localhost;Port=3306;Database=musicdb;User=root;Password=Leotzack99!;"));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Other formats for client like Xml
builder.Services.AddMvc().AddXmlSerializerFormatters();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

/* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -*/
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Create Db once with ensure()
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
//     db.Database.EnsureCreated();
// }
// // Alternative in one line -^
// app.Services.CreateScope().ServiceProvider.GetRequiredService<ApiDbContext>().Database.EnsureCreated();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Use swagger
app.UseSwagger();
app.UseSwaggerUI();

app.Run();