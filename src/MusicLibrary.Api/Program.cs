using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("MusicLibrary");
builder.Services.Configure<NavidromeOptions>(builder.Configuration.GetSection("Navidrome"));

builder.Services.AddHttpClient<NavidromeClient>();
builder.Services.AddScoped<INavidromeClient>(sp => sp.GetRequiredService<NavidromeClient>());

builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString!));
builder.Services.AddSingleton<INpgsqlConnectionFactory, NpgsqlConnectionFactory>();
builder.Services.AddScoped<DatabaseInitializer>();

builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IAlbumRepository, AlbumRepository>();
builder.Services.AddScoped<ITrackRepository, TrackRepository>();

builder.Services.AddScoped<IArtistService, ArtistService>();
builder.Services.AddScoped<IAlbumService, AlbumService>();
builder.Services.AddScoped<ITrackService, TrackService>();
builder.Services.AddScoped<ITagReaderService,TagReaderService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowSpecificOrigin",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();



app.UseDefaultFiles();   // serve index.html alla radice "/"
app.UseStaticFiles();    // serve i file dentro wwwroot

app.UseCors("AllowSpecificOrigin");
app.ConfigureApi();
app.MapFallbackToFile("index.html");  // route sconosciute → Vue (per il router di Vue)

app.Run();
