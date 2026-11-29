using Aspire.Hosting.Dotnet;

var builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<ParameterResource> postgresUser = builder.AddParameterFromConfiguration("POSTGRESUSER", "POSTGRESUSER", secret: true);
IResourceBuilder<ParameterResource> postgresPassword = builder.AddParameterFromConfiguration("POSTGRESPASSWORD", "POSTGRESPASSWORD", secret: true);
IResourceBuilder<ParameterResource> rabbitUser = builder.AddParameterFromConfiguration("RABBITUSER", "RABBITUSER", secret: true);
IResourceBuilder<ParameterResource> rabbitPassword = builder.AddParameterFromConfiguration("RABBITPASSWORD", "RABBITPASSWORD", secret: true);

IResourceBuilder<PostgresServerResource> postgres = builder.AddPostgres("DbServer", postgresUser, postgresPassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(5432)
    .WithDataVolume();

IResourceBuilder<PostgresDatabaseResource> catalogDatabase = postgres.AddDatabase("CatalogDatabase");
IResourceBuilder<PostgresDatabaseResource> basketDatabase = postgres.AddDatabase("BasketDatabase");

IResourceBuilder<SqlServerServerResource> sqlServer = builder.AddSqlServer("SqlServer")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(1433)
    .WithDataVolume();

IResourceBuilder<SqlServerDatabaseResource> orderingDb = sqlServer.AddDatabase("OrderingDatabase");

IResourceBuilder<RabbitMQServerResource> rabbitMq = builder.AddRabbitMQ("RabbitMQ", rabbitUser, rabbitPassword)
    .WithManagementPlugin();

IResourceBuilder<RedisResource> redis = builder.AddRedis("RedisCache")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(6379);

string servicesBasePath = Path.Combine("..", "..", "src", "Services");
string catalogServicePath = Path.Combine(servicesBasePath, "Catalog", "Microstore.Services.CatalogApi", "Microstore.Services.CatalogApi.csproj");
IResourceBuilder<DotnetProjectResource> catalogApi = builder
    .AddDotnetProject("microstore-services-catalogapi", catalogServicePath)
    .WithReference(catalogDatabase)
    .WaitFor(catalogDatabase);

string discountGrpcServicePath = Path.Combine(servicesBasePath, "Discount", "Microstore.Service.DiscountGrpc", "Microstore.Service.DiscountGrpc.csproj");
IResourceBuilder<DotnetProjectResource> discountGrpc = builder
    .AddDotnetProject("microstore-service-discountgrpc", discountGrpcServicePath)
    .WithEnvironment("ConnectionStrings:DiscountsDatabase", "Data Source=discounts.db")
    .WithEndpoint(port: 8080, targetPort: 9080, "grpc");

string basketServicePath = Path.Combine(servicesBasePath, "Basket", "Microstore.Service.BasketApi", "Microstore.Service.BasketApi.csproj");
IResourceBuilder <DotnetProjectResource> basketApi = builder
    .AddDotnetProject("microstore-service-basketapi", basketServicePath)
    .WithReference(redis)
    .WithReference(discountGrpc)
    .WithReference(rabbitMq)
    .WithReference(basketDatabase)
    .WaitFor(discountGrpc)
    .WaitFor(rabbitMq)
    .WaitFor(basketDatabase);

string orderingServicePath = Path.Combine(servicesBasePath, "Ordering", "Microstore.Service.OrderingApi", "Microstore.Service.OrderingApi.csproj");
IResourceBuilder<DotnetProjectResource> orderingApi = builder
    .AddDotnetProject("microstore-service-orderingapi", orderingServicePath)
    .WithReference(rabbitMq)
    .WithReference(orderingDb)
    .WaitFor(rabbitMq)
    .WaitFor(orderingDb);

string yarpApiGatewayServicePath = Path.Combine("..", "..", "src", "ApiGateways", "Microstore.ApiGateways.YarpApiGateway", "Microstore.ApiGateways.YarpApiGateway.csproj");
IResourceBuilder <DotnetProjectResource> apiGateway = builder
    .AddDotnetProject("microstore-apigateway", yarpApiGatewayServicePath)
    .WithEnvironment("ReverseProxy__Clusters__catalog-cluster__Destinations__default__Address", catalogApi.GetEndpoint("https"))
    .WithEnvironment("ReverseProxy__Clusters__basket-cluster__Destinations__default__Address", basketApi.GetEndpoint("https"))
    .WithEnvironment("ReverseProxy__Clusters__ordering-cluster__Destinations__default__Address", orderingApi.GetEndpoint("https"))
    .WaitFor(basketApi)
    .WaitFor(orderingApi)
    .WaitFor(catalogDatabase);

await builder.Build().RunAsync();