using HackerNewsBestStories.Application.Abstractions;
using HackerNewsBestStories.Infrastructure.Clients;
using HackerNewsBestStories.Infrastructure.Options;
using HackerNewsBestStories.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

// HackerNews options
builder.Services
    .AddOptions<HackerNewsOptions>()
    .Bind(builder.Configuration.GetSection(HackerNewsOptions.SectionName))
    .ValidateOnStart();

// Cache options
builder.Services
    .AddOptions<CacheOptions>()
    .Bind(builder.Configuration.GetSection(CacheOptions.SectionName))
    .ValidateOnStart();

var hnOptions = builder.Configuration
    .GetSection(HackerNewsOptions.SectionName)
    .Get<HackerNewsOptions>()
    ?? throw new InvalidOperationException("HackerNews configuration section is missing.");

builder.Services
    .AddHttpClient<IHackerNewsClient, HackerNewsClient>(client =>
    {
        client.BaseAddress = new Uri(hnOptions.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(hnOptions.TimeoutSeconds);
    })
    .AddStandardResilienceHandler();

builder.Services.AddSingleton<IBestStoriesService, BestStoriesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();