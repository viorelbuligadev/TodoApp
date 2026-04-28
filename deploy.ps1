param(
    [string]$Stack = "todo-dev"
)

$ErrorActionPreference = "Continue"

. "$PSScriptRoot\secrets.ps1"

$InfraDir = Join-Path $PSScriptRoot "infrastructure"

Write-Host "==> Logging in to Azure..."
$account = az account show 2>$null | ConvertFrom-Json
if (-not $account)
{
    az login
}

Write-Host "==> Logging in to Pulumi..."
$pulumiUser = pulumi whoami 2>$null
if (-not $pulumiUser)
{
    pulumi login
}

Write-Host "==> Selecting Pulumi stack: $Stack"
Set-Location $InfraDir
pulumi stack select $Stack 2>$null
if ($LASTEXITCODE -ne 0)
{
    pulumi stack init $Stack
}

$existingConnectionString = pulumi config get supabaseConnectionString 2>$null
if (-not $existingConnectionString)
{
    $secureConn = Read-Host "Enter Supabase connection string" -AsSecureString
    $connString = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
        [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureConn)
    )
    pulumi config set --secret supabaseConnectionString $connString
}

$existingJwtSecret = pulumi config get jwtSecret 2>$null
if (-not $existingJwtSecret)
{
    if (-not $JWT_SECRET)
    {
        $secureJwt = Read-Host "Enter JWT secret (min 32 chars)" -AsSecureString
        $JWT_SECRET = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
            [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureJwt)
        )
    }
    pulumi config set --secret jwtSecret $JWT_SECRET
}

$existingDockerUser = pulumi config get dockerHubUsername 2>$null
if (-not $existingDockerUser)
{
    $dockerHubUsername = Read-Host "Enter Docker Hub username"
    pulumi config set dockerHubUsername $dockerHubUsername
}

$existingDockerPassword = pulumi config get dockerHubPassword 2>$null
if (-not $existingDockerPassword)
{
    if (-not $DOCKER_HUB_PASSWORD)
    {
        $secureDockerPassword = Read-Host "Enter Docker Hub password/token" -AsSecureString
        $DOCKER_HUB_PASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
            [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureDockerPassword)
        )
    }
    pulumi config set --secret dockerHubPassword $DOCKER_HUB_PASSWORD
}

Write-Host "==> Deploying infrastructure..."
pulumi up --yes

Write-Host ""
Write-Host "Infrastructure deployed!" -ForegroundColor Green
Write-Host "  API URL: $(pulumi stack output ApiUrl)"
Write-Host "  Web URL: $(pulumi stack output WebUrl)"
Write-Host ""
Write-Host "To build and push app images, run: .\update-app.ps1" -ForegroundColor Yellow
