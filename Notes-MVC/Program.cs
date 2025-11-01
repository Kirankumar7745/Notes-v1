

using Notes.Application.Interface;
using Notes.Application.Service;
using Notes.Domain.Interface;
using Notes.Infrastructure.Repositories;

const string AppName = "Notes";
const string ServiceName = "ms-notes";
var configuration = GetConfiguration();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// configuring the connection related things
ConfigureServices(builder.Services, builder.Configuration, builder.Environment.IsDevelopment());

// Configure Serilog
builder.Host.UseSerilog((hostContext, services, config) => {
    config
    .Enrich.WithProperty("ApplicationContext", AppName)
    .Enrich.WithProperty("ServiceContext", ServiceName)
    .ReadFrom.Configuration(configuration)
    .Enrich.WithCorrelationIdHeader();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notes}/{action=Index}/{id?}");

app.Run();


static void ConfigureServices(IServiceCollection services, IConfiguration config, bool IsDevelopementEnvironment)
{
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    services.AddDbContext<NotesDbContext>(options => {
        if (IsDevelopementEnvironment)
        {
            options.EnableDetailedErrors();
        }
        options.UseSqlServer(config.GetConnectionString("DefaultConnection"),
            b=> b.MigrationsAssembly("Notes.Infrastructure"));
    });

    services.AddScoped<INotesRepository, NotesRepository>();
    services.AddScoped<INotesService, NotesService>();

}

static IConfiguration GetConfiguration()
{
    var builder = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddEnvironmentVariables()
        .AddUserSecrets(Assembly.GetExecutingAssembly());


    return builder.Build();
}