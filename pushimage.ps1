param(
    [string]$ImageTag = "latest"
)

$ErrorActionPreference = "Continue"

$ImageName = "todoapp-web"
$InfraDir = Join-Path $PSScriptRoot "infrastructure"
$WebDir = Join-Path $PSScriptRoot "TodoApp.Web"

Set-Location $InfraDir
$dockerHubUsername = pulumi config get dockerHubUsername 2>$null
$dockerHubPassword = pulumi config get dockerHubPassword 2>$null

if (-not $dockerHubUsername) {
    $dockerHubUsername = Read-Host "Enter Docker Hub username"
}

if (-not $dockerHubPassword) {
    $securePassword = Read-Host "Enter Docker Hub password/token" -AsSecureString
    $dockerHubPassword = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
        [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
    )
}

Write-Host "==> Logging in to Docker Hub..."
echo $dockerHubPassword | docker login --username $dockerHubUsername --password-stdin

if ($LASTEXITCODE -ne 0) {
    Write-Host "Docker Hub login failed. Check your credentials." -ForegroundColor Red
    exit 1
}

Write-Host "==> Building Docker image..."
docker build -t "$dockerHubUsername/$ImageName`:$ImageTag" $WebDir

if ($LASTEXITCODE -ne 0) {
    Write-Host "Docker build failed." -ForegroundColor Red
    exit 1
}

Write-Host "==> Pushing image to Docker Hub..."
docker push "$dockerHubUsername/$ImageName`:$ImageTag"

if ($LASTEXITCODE -ne 0) {
    Write-Host "Docker push failed." -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Image pushed successfully: $dockerHubUsername/$ImageName`:$ImageTag" -ForegroundColor Green
