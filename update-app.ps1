param(
    [string]$ImageTag = (Get-Date -Format "yyyyMMddHHmm")
)

$ErrorActionPreference = "Continue"

. "$PSScriptRoot\secrets.ps1"

$RootDir = $PSScriptRoot
$InfraDir = Join-Path $PSScriptRoot "infrastructure"

Set-Location $InfraDir
$dockerHubUsername = pulumi config get dockerHubUsername 2>$null
$dockerHubPassword = pulumi config get dockerHubPassword 2>$null

if (-not $dockerHubUsername)
{
    $dockerHubUsername = Read-Host "Enter Docker Hub username"
}

if (-not $dockerHubPassword)
{
    if ($DOCKER_HUB_PASSWORD)
    {
        $dockerHubPassword = $DOCKER_HUB_PASSWORD
    }
    else
    {
        $securePassword = Read-Host "Enter Docker Hub password/token" -AsSecureString
        $dockerHubPassword = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
            [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
        )
    }
}

Write-Host "==> Logging in to Azure..."
$account = az account show 2>$null | ConvertFrom-Json
if (-not $account)
{
    az login
}

Write-Host "==> Logging in to Docker Hub..."
echo $dockerHubPassword | docker login --username $dockerHubUsername --password-stdin

if ($LASTEXITCODE -ne 0)
{
    Write-Host "Docker Hub login failed." -ForegroundColor Red
    exit 1
}

Write-Host "==> Using image tag: $ImageTag"

# Build and push API image
Write-Host "==> Building and pushing API image..."
docker build -t "$dockerHubUsername/todoapp-api`:$ImageTag" -f "$RootDir\TodoApp.Api\Dockerfile" $RootDir

if ($LASTEXITCODE -ne 0)
{
    Write-Host "API image build failed." -ForegroundColor Red
    exit 1
}

docker push "$dockerHubUsername/todoapp-api`:$ImageTag"

if ($LASTEXITCODE -ne 0)
{
    Write-Host "API image push failed." -ForegroundColor Red
    exit 1
}

# Build and push Web image
Write-Host "==> Building and pushing Web image..."
docker build -t "$dockerHubUsername/todoapp-web`:$ImageTag" -f "$RootDir\TodoApp.Web\Dockerfile" $RootDir

if ($LASTEXITCODE -ne 0)
{
    Write-Host "Web image build failed." -ForegroundColor Red
    exit 1
}

docker push "$dockerHubUsername/todoapp-web`:$ImageTag"

if ($LASTEXITCODE -ne 0)
{
    Write-Host "Web image push failed." -ForegroundColor Red
    exit 1
}

# Update both Container Apps
Write-Host "==> Updating Container Apps..."
az containerapp update `
    --name todoapp-api `
    --resource-group todoapp-rg `
    --image "$dockerHubUsername/todoapp-api`:$ImageTag" `
    --revision-suffix $ImageTag

az containerapp update `
    --name todoapp-web `
    --resource-group todoapp-rg `
    --image "$dockerHubUsername/todoapp-web`:$ImageTag" `
    --revision-suffix $ImageTag

Write-Host ""
Write-Host "App updated successfully! (tag: $ImageTag)" -ForegroundColor Green
