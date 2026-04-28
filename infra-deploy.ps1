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

Set-Location $InfraDir

Write-Host "==> Selecting Pulumi stack: $Stack"
pulumi stack select $Stack 2>$null
if ($LASTEXITCODE -ne 0)
{
    pulumi stack init $Stack
}

Write-Host "==> Deploying infrastructure..."
pulumi up --yes

$appUrl = pulumi stack output AppUrl

Write-Host ""
Write-Host "Deployment complete!" -ForegroundColor Green
Write-Host "  App URL: $appUrl"
