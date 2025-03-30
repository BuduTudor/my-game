using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using MyGame.Api.Hubs;
using MyGame.Api.Services;
using MyGame.Database;
using MyGame.Infrastructure;
using MyGame.Infrastructure.Configuration;
using MyGame.Infrastructure.Middlewares;
using MyGame.Packages.Hubs;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddResponseCompression();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Any",
        builder =>
            builder
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true)
                .AllowCredentials());
});

builder.Services.AddHostedService<GameLogicBackgroundService>();

builder.Services.AddSignalR();

builder.Services.AddMediator(config =>
{
    config.Namespace = "MyGame.Mediator";
    config.ServiceLifetime = ServiceLifetime.Transient;
});

var connectionString = builder.Configuration.GetConnectionString("MyGameDatabase");

builder.Services.AddDbContext<MyGameContext>(options => options.UseNpgsql(connectionString));

var storageOptionsSection = builder.Configuration.GetSection("StorageOptions");
builder.Services.Configure<StorageOptions>(storageOptionsSection);
var storageOptions = storageOptionsSection.Get<StorageOptions>() ?? throw new ArgumentNullException(nameof(StorageOptions));

builder.Services.AddQuartz(x =>
{
    x.UseDefaultThreadPool();
    x.UseInMemoryStore();
});

builder.Services.AddQuartzHostedService(x =>
{
    x.WaitForJobsToComplete = true;
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterType<GameCoordinator>().As<IGameCoordinator>();
    builder.RegisterType<GameRoundCreator>().As<IGameRoundCreator>();
});

var modules = new List<DependencyModule>
{
    new MyGame.Infrastructure.Module(),
    new MyGame.Security.Module(),
    new MyGame.Packages.Module()
};

foreach (var module in modules)
{
    module.ConfigureServices(builder.Services, builder.Configuration);
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyGameContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseResponseCompression();

app.UseRouting();
app.UseCors("Any");

app.UseDefaultFiles();

app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(storageOptions.Path, "Packages")),
    RequestPath = new PathString("/package/assets")
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(storageOptions.Path, "Avatars")),
    RequestPath = new PathString("/avatars")
});

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.MapHub<SessionHub>("/hubs/session");
app.MapHub<PackageUploadHub>("/hubs/packageUpload");

app.Run();
