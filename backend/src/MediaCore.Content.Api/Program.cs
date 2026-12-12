using MediaCore.Application;
using MediaCore.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddApplication();
builder.AddInfrastructure();
builder.AddSeqEndpoint("seq");

var app = builder.Build();
app.MapDefaultEndpoints();

await app.RunAsync().ConfigureAwait(false);
