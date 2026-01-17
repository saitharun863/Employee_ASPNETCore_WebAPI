using EmployeeService.Repository;
using EmployeeService.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();      //ADDED
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<IEmployeeRepository,EmployeeRepository>();
builder.Services.AddDbContext<EmpDbContext>(d=>d.UseSqlServer(builder.Configuration.GetConnectionString("Conn")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();      //ADDED

app.Run();
