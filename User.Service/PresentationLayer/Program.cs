using InnoShop.User.Service.DataAccessLayer;
using User.Service.BusinessLogicLayer;
using User.Service.DataAccessLayer;
using User.Service.PresentationLayer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
builder.Services.AddDataAccessLayer(connectionString);
builder.Services.AddBusinessLogicLayer();
builder.Services.AddPresentationLayer();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.AddPresentationLayer();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
