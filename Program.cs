using ProfixApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.ConfigureServices(builder.Configuration);


var app = builder.Build();

await app.BuildServices();
app.Run();
