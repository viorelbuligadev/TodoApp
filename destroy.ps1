param(
    [string]$Stack = "todo-dev"
)

$ErrorActionPreference = "Stop"

. "$PSScriptRoot\secrets.ps1"

$InfraDir = Join-Path $PSScriptRoot "infrastructure"

Write-Host "WARNING: This will destroy all Azure resources in stack '$Stack'." -ForegroundColor Yellow
$confirm = Read-Host "Type the stack name to confirm"

if ($confirm -ne $Stack)
{
    Write-Host "Aborted." -ForegroundColor Red
    exit 1
}

Write-Host "==> Logging in to Azure..."
$account = az account show 2>$null | ConvertFrom-Json
if (-not $account)
{
    az login
}

Set-Location $InfraDir
pulumi stack select $Stack
pulumi destroy --yes

Write-Host ""
Write-Host "All resources destroyed." -ForegroundColor Green
