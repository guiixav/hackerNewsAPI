var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// Register Hacker News client
builder.Services.AddHttpClient<Hacker_News_API_Test.Services.IHackerNewsClient, Hacker_News_API_Test.Services.HackerNewsClient>(client =>
{
    client.BaseAddress = new Uri("https://hacker-news.firebaseio.com/v0/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Register BestStoriesService
builder.Services.AddScoped<Hacker_News_API_Test.Services.IBestStoriesService, Hacker_News_API_Test.Services.BestStoriesService>();

// bind BestStories options
builder.Services.Configure<Hacker_News_API_Test.Services.BestStoriesOptions>(builder.Configuration.GetSection("BestStories"));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
