using AutoMapper;
using bll;
using dal;
using dal.modules;
using dto;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<EventsManagementContext>(options => options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=events_managementnew;TrustServerCertificate=True;Trusted_Connection=True;")); 


builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddScoped(typeof(Itype_eventDal), typeof(type_eventDal));
builder.Services.AddScoped(typeof(Itype_eventBll), typeof(type_eventBll));
builder.Services.AddScoped(typeof(IusersDal), typeof(usersDal));
builder.Services.AddScoped(typeof(IusersBll), typeof(usersBll));
builder.Services.AddScoped(typeof(IassociationDal), typeof(associationDal));
builder.Services.AddScoped(typeof(IassociationBll), typeof(associationBll));
builder.Services.AddScoped(typeof(Ibusiness_ownerDal), typeof(testbw));
builder.Services.AddScoped(typeof(Ibusiness_ownerBll), typeof(testbwBll));
builder.Services.AddScoped(typeof(IcategoryDal), typeof(categoryDal));
builder.Services.AddScoped(typeof(IcategoryBll), typeof(categoryBll));
builder.Services.AddScoped(typeof(IsettingEventDal), typeof(settingEventDal));
builder.Services.AddScoped(typeof(IsettingEventBll), typeof(settingEventBll));

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowOrigin",
        builder =>
        {
            builder.WithOrigins("http://localhost:7279","https://localhost:3000" )
                                .AllowAnyHeader()
                                .AllowAnyMethod();
        });
});
var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Shows UseCors with CorsPolicyBuilder.
app.UseCors(builder =>
{
    builder
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader();
});


app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
