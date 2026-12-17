using FluentValidation.AspNetCore;
using MessagePack;
using MessagePack.Resolvers;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using MyGame.Database;
using MyGame.Infrastructure;
using MyGame.Infrastructure.Configuration;
using MyGame.Infrastructure.Middlewares;
using MyGame.Packages.Hubs;
using MyGame.Security.Middlewares;
using MyGame.Sessions.Hubs;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddResponseCompression();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Any",
        policyBuilder =>
            policyBuilder
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()
                .WithOrigins("http://localhost:4200"));
});

builder.Services.AddSignalR()
    .AddMessagePackProtocol(options =>
    {
        options.SerializerOptions = MessagePackSerializerOptions.Standard
            .WithResolver(ContractlessStandardResolver.Instance)
            .WithSecurity(MessagePackSecurity.UntrustedData);
    });

builder.Services.AddMediator(config =>
{
    config.Namespace = "MyGame.Mediator";
    config.ServiceLifetime = ServiceLifetime.Singleton;
});

var connectionString = builder.Configuration.GetConnectionString("MyGameDatabase");

builder.Services.AddDbContext<MyGameContext>(options => options.UseNpgsql(connectionString),
    optionsLifetime: ServiceLifetime.Singleton);
builder.Services.AddDbContextFactory<MyGameContext>(options => options.UseNpgsql(connectionString));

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

var modules = new List<DependencyModule>
{
    new MyGame.Infrastructure.Module(),
    new MyGame.Security.Module(),
    new MyGame.Packages.Module(),
    new MyGame.Sessions.Module()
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

app.UseSwagger();
app.UseSwaggerUI();

app.UseResponseCompression();

app.UseRouting();
app.UseCors("Any");

app.UseDefaultFiles();

app.UseStaticFiles();
var packagesPath = Path.Combine(storageOptions.Path, "Packages");
if (!Directory.Exists(packagesPath))
{
    Directory.CreateDirectory(packagesPath);
}
var contentTypeProvider = new FileExtensionContentTypeProvider
{
    Mappings =
    {
        [".opus"] = "audio/ogg"
    }
};
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(packagesPath),
    RequestPath = new PathString("/package/assets"),
    ContentTypeProvider = contentTypeProvider,
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append(
            "Cache-Control", "public, max-age=604800");
    }
});
var avatarsPath = Path.Combine(storageOptions.Path, "Avatars");
if (!Directory.Exists(avatarsPath))
{
    Directory.CreateDirectory(avatarsPath);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(avatarsPath),
    RequestPath = new PathString("/avatars")
});

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<UserContextMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.MapHub<SessionHub>("/hubs/session");
app.MapHub<PackageUploadHub>("/hubs/packageUpload");

app.MapFallbackToFile("index.html");

app.Run();
