using Microsoft.EntityFrameworkCore;
using QuizApp.Data;
using QuizApp.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();


using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

if(!dbContext.Questions.Any())
    {

    var question1Answer = Guid.NewGuid();
    var question1 = new Question


    {
        Text = "What is the capital of France?",
        Options = new List<Option>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Text = "Auckland"
            },

             new()
            {
                Id = Guid.NewGuid(),
                Text = "Wellington"
            },

              new()
            {
                Id = question1Answer,
                Text = "Paris"
            },


        },
        CorrectOption = question1Answer
     };


    var question2Answer = Guid.NewGuid();
    var question2 = new Question


    {
        Text = "What is the capital of India?",
        Options = new List<Option>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Text = "Auckland"
            },

             new()
            {
                Id = question2Answer,
                Text = "New Delhi"
            },

              new()
            {
                Id = Guid.NewGuid(),
                Text = "Nepal"
            }
        },
        CorrectOption = question2Answer
    };

    var question3Answer = Guid.NewGuid();
    var question3 = new Question


    {
        Text = "What is the capital of Uttar Pradesh?",
        Options = new List<Option>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Text = "Auckland"
            },

             new()
            {
                Id = question3Answer,
                Text = "Lucknow"
            },

              new()
            {
                Id = Guid.NewGuid(),
                Text = "Kerala"
            }
        },
        CorrectOption = question3Answer
    };

    dbContext.Questions.AddRange([question1, question2, question3]);
    dbContext.SaveChanges();
}




// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Quiz}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
