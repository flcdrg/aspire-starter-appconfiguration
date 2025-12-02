var builder = DistributedApplication.CreateBuilder(args);

var appConfig = builder.AddAzureAppConfiguration("appconfig")
    .RunAsEmulator();

var apiService = builder.AddProject<Projects.aspire_starter_appconfiguration_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.aspire_starter_appconfiguration_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService)
    .WaitFor(appConfig)
    .WithReference(appConfig);

builder.Build().Run();
