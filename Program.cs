using Microsoft.EntityFrameworkCore;
using PeopleApi.Data;
using PeopleApi.Services;

var builder = WebApplication.CreateBuilder(args);

// חיבור למסד נתונים
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"))
);

// הזרקת שירותים
builder.Services.AddScoped<PersonService>();

// ? הגדרת מדיניות CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // כתובת של Angular בפיתוח
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// תמיכה בבקרים ו-Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// שימוש ב-Swagger בסביבת פיתוח
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ? הפעלת CORS - חשוב לפני Authorization
app.UseCors("AllowAngularClient");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
