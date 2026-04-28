using Pulumi;
using Pulumi.AzureNative.App;
using Pulumi.AzureNative.App.Inputs;
using Pulumi.AzureNative.OperationalInsights;
using Pulumi.AzureNative.OperationalInsights.Inputs;
using Pulumi.AzureNative.Resources;
using Pulumi.AzureNative.Storage;
using Pulumi.AzureNative.Storage.Inputs;

class TodoAppStack : Stack
{
    [Output] public Output<string> ApiUrl { get; private set; }
    [Output] public Output<string> WebUrl { get; private set; }

    public TodoAppStack()
    {
        var config = new Config();
        var supabaseConnectionString = config.RequireSecret("supabaseConnectionString");
        var jwtSecret = config.RequireSecret("jwtSecret");
        var dockerHubUsername = config.Require("dockerHubUsername");
        var dockerHubPassword = config.RequireSecret("dockerHubPassword");
        var sendGridApiKey = config.RequireSecret("sendGridApiKey");
        var sendGridFromEmail = config.Get("sendGridFromEmail") ?? "vbuliga.contact@gmail.com";
        var sendGridFromName = config.Get("sendGridFromName") ?? "TodoApp";

        // Resource Group
        var resourceGroup = new ResourceGroup("todoapp-rg", new ResourceGroupArgs
        {
            ResourceGroupName = "todoapp-rg",
            Location = "westeurope",
        });

        // Log Analytics Workspace
        var logWorkspace = new Workspace("todoapp-logs", new WorkspaceArgs
        {
            ResourceGroupName = resourceGroup.Name,
            Location = resourceGroup.Location,
            WorkspaceName = "todoapp-logs",
            Sku = new WorkspaceSkuArgs { Name = WorkspaceSkuNameEnum.PerGB2018 },
            RetentionInDays = 30,
        });

        var workspaceSharedKeys = Output.Tuple(resourceGroup.Name, logWorkspace.Name)
            .Apply(t => GetSharedKeys.InvokeAsync(new GetSharedKeysArgs
            {
                ResourceGroupName = t.Item1,
                WorkspaceName = t.Item2,
            }));

        // Storage Account for Data Protection keys
        var storageAccount = new StorageAccount("todoapp-dp-storage", new Pulumi.AzureNative.Storage.StorageAccountArgs
        {
            ResourceGroupName = resourceGroup.Name,
            Location = resourceGroup.Location,
            AccountName = "todoappdpkeys",
            Kind = Kind.StorageV2,
            Sku = new Pulumi.AzureNative.Storage.Inputs.SkuArgs { Name = Pulumi.AzureNative.Storage.SkuName.Standard_LRS },
            AllowBlobPublicAccess = false,
        });

        var dataProtectionContainer = new BlobContainer("dataprotection", new BlobContainerArgs
        {
            ResourceGroupName = resourceGroup.Name,
            AccountName = storageAccount.Name,
            ContainerName = "dataprotection",
            PublicAccess = PublicAccess.None,
        });

        var storageKey = Output.Tuple(resourceGroup.Name, storageAccount.Name)
            .Apply(t => ListStorageAccountKeys.InvokeAsync(new ListStorageAccountKeysArgs
            {
                ResourceGroupName = t.Item1,
                AccountName = t.Item2,
            }))
            .Apply(keys => keys.Keys[0].Value);

        var storageConnectionString = Output.Tuple(storageAccount.Name, storageKey)
            .Apply(t => $"DefaultEndpointsProtocol=https;AccountName={t.Item1};AccountKey={t.Item2};EndpointSuffix=core.windows.net");

        // Container Apps Environment
        var environment = new ManagedEnvironment("todoapp-env", new ManagedEnvironmentArgs
        {
            ResourceGroupName = resourceGroup.Name,
            Location = resourceGroup.Location,
            EnvironmentName = "todoapp-env",
            AppLogsConfiguration = new AppLogsConfigurationArgs
            {
                Destination = "log-analytics",
                LogAnalyticsConfiguration = new LogAnalyticsConfigurationArgs
                {
                    CustomerId = logWorkspace.CustomerId,
                    SharedKey = workspaceSharedKeys.Apply(k => k.PrimarySharedKey!),
                },
            },
        });

        // API Container App
        var apiApp = new ContainerApp("todoapp-api", new ContainerAppArgs
        {
            ResourceGroupName = resourceGroup.Name,
            Location = resourceGroup.Location,
            ContainerAppName = "todoapp-api",
            ManagedEnvironmentId = environment.Id,
            Configuration = new ConfigurationArgs
            {
                Ingress = new IngressArgs
                {
                    External = true,
                    TargetPort = 8080,
                    Transport = IngressTransportMethod.Auto,
                },
                Registries = new[]
                {
                    new RegistryCredentialsArgs
                    {
                        Server = "index.docker.io",
                        Username = dockerHubUsername,
                        PasswordSecretRef = "dockerhub-password",
                    },
                },
                Secrets = new[]
                {
                    new SecretArgs { Name = "dockerhub-password", Value = dockerHubPassword },
                    new SecretArgs { Name = "db-connection-string", Value = supabaseConnectionString },
                    new SecretArgs { Name = "jwt-secret", Value = jwtSecret },
                    new SecretArgs { Name = "sendgrid-api-key", Value = sendGridApiKey },
                },
            },
            Template = new TemplateArgs
            {
                Containers = new[]
                {
                    new ContainerArgs
                    {
                        Name = "todoapp-api",
                        Image = $"{dockerHubUsername}/todoapp-api:latest",
                        Resources = new ContainerResourcesArgs { Cpu = 0.5, Memory = "1Gi" },
                        Env = new[]
                        {
                            new EnvironmentVarArgs { Name = "ASPNETCORE_ENVIRONMENT", Value = "Production" },
                            new EnvironmentVarArgs { Name = "ConnectionStrings__DefaultConnection", SecretRef = "db-connection-string" },
                            new EnvironmentVarArgs { Name = "Jwt__Secret", SecretRef = "jwt-secret" },
                            new EnvironmentVarArgs { Name = "Jwt__Issuer", Value = "TodoApp.Api" },
                            new EnvironmentVarArgs { Name = "Jwt__Audience", Value = "TodoApp.Mobile" },
                            new EnvironmentVarArgs { Name = "Jwt__AccessTokenMinutes", Value = "15" },
                            new EnvironmentVarArgs { Name = "SendGrid__ApiKey", SecretRef = "sendgrid-api-key" },
                            new EnvironmentVarArgs { Name = "SendGrid__FromEmail", Value = sendGridFromEmail },
                            new EnvironmentVarArgs { Name = "SendGrid__FromName", Value = sendGridFromName },
                        },
                    },
                },
                Scale = new ScaleArgs { MinReplicas = 0, MaxReplicas = 3 },
            },
        });

        var apiUrl = environment.DefaultDomain.Apply(domain => $"https://todoapp-api.{domain}");

        // Web Container App
        var webApp = new ContainerApp("todoapp-web", new ContainerAppArgs
        {
            ResourceGroupName = resourceGroup.Name,
            Location = resourceGroup.Location,
            ContainerAppName = "todoapp-web",
            ManagedEnvironmentId = environment.Id,
            Configuration = new ConfigurationArgs
            {
                Ingress = new IngressArgs
                {
                    External = true,
                    TargetPort = 8080,
                    Transport = IngressTransportMethod.Auto,
                },
                Registries = new[]
                {
                    new RegistryCredentialsArgs
                    {
                        Server = "index.docker.io",
                        Username = dockerHubUsername,
                        PasswordSecretRef = "dockerhub-password",
                    },
                },
                Secrets = new[]
                {
                    new SecretArgs { Name = "dockerhub-password", Value = dockerHubPassword },
                    new SecretArgs { Name = "dp-storage-connection", Value = storageConnectionString },
                },
            },
            Template = new TemplateArgs
            {
                Containers = new[]
                {
                    new ContainerArgs
                    {
                        Name = "todoapp-web",
                        Image = $"{dockerHubUsername}/todoapp-web:latest",
                        Resources = new ContainerResourcesArgs { Cpu = 0.5, Memory = "1Gi" },
                        Env = new[]
                        {
                            new EnvironmentVarArgs { Name = "ASPNETCORE_ENVIRONMENT", Value = "Production" },
                            new EnvironmentVarArgs { Name = "Api__BaseUrl", Value = apiUrl },
                            new EnvironmentVarArgs { Name = "DataProtection__StorageConnectionString", SecretRef = "dp-storage-connection" },
                        },
                    },
                },
                Scale = new ScaleArgs { MinReplicas = 0, MaxReplicas = 3 },
            },
        });

        ApiUrl = apiUrl;
        WebUrl = environment.DefaultDomain.Apply(domain => $"https://todoapp-web.{domain}");
    }
}
