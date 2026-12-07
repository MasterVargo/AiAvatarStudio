using AiAvatar.Server.Data;
using AiAvatar.Server.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Подключаем SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=ai_avatar.db"));

var app = builder.Build();

// Автоматическое создание БД и начальных данных при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        var defaultUser = new User { Username = "Student", PasswordHash = "12345" };
        db.Users.Add(defaultUser);
        db.SaveChanges();

        db.Avatars.Add(new Avatar
        {
            UserId = defaultUser.Id,
            Name = "Алиса",
            AppearanceTags = "киберпанк, неоновые акценты, короткая стрижка",
            PersonalityTags = "дружелюбная, любознательная, с легким юмором"
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
