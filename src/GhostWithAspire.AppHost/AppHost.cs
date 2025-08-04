var builder = DistributedApplication.CreateBuilder(args);

var mailpit = builder.AddMailPit("mailpit");

var ghost = builder.AddContainer("ghost", "ghost")
    .WithEnvironment("NODE_ENV", "development")
    .WithHttpEndpoint(targetPort: 2368)
    .WithEnvironment("mail__from", "postmaster@mycompany.com")
    .WithEnvironment("mail__transport", "SMTP")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithVolume("ghost-data", "/var/lib/ghost");

ghost.WithEnvironment((context) =>
{
    context.EnvironmentVariables.Add("url", ghost.GetEndpoint("http").Url);
    context.EnvironmentVariables.Add("mail__options__host", mailpit.Resource.Name);
    context.EnvironmentVariables.Add("mail__options__port", mailpit.GetEndpoint("smtp").TargetPort!);
});

builder.Build().Run();