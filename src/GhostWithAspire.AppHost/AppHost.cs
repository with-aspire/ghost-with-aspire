var builder = DistributedApplication.CreateBuilder(args);

var mailpit = builder.AddMailPit("mailpit");

var ghost = builder.AddContainer("ghost", "ghost:6.0.0")
    .WithEnvironment("NODE_ENV", "development")
    .WithHttpEndpoint(targetPort: 2368)
    .WithEnvironment("mail__from", "postmaster@mycompany.com")
    .WithEnvironment("mail__transport", "SMTP")
    .WithEnvironment((context) =>
    {
        var endpointResource = (IResourceWithEndpoints)context.Resource;
        context.EnvironmentVariables.Add("url", endpointResource.GetEndpoint("http").Url);
        context.EnvironmentVariables.Add("mail__options__host", mailpit.GetEndpoint("smtp").Property(EndpointProperty.Host));
        context.EnvironmentVariables.Add("mail__options__port", mailpit.GetEndpoint("smtp").Property(EndpointProperty.Port));
    });

builder.Build().Run();