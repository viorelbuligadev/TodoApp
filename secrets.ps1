# Dot-source this in other scripts: . "$PSScriptRoot\secrets.ps1"
# Reads secrets.local and sets variables in the caller's scope.
# Also sets $env:PULUMI_CONFIG_PASSPHRASE so Pulumi never prompts.

$secretsFile = Join-Path $PSScriptRoot "secrets.local"

if (-not (Test-Path $secretsFile))
{
    Write-Host "secrets.local not found. Copy secrets.local.example to secrets.local and fill in your values." -ForegroundColor Red
    exit 1
}

foreach ($line in Get-Content $secretsFile)
{
    if ($line -match '^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.+)$')
    {
        $varName = $Matches[1].Trim()
        $varValue = $Matches[2].Trim()
        Set-Variable -Name $varName -Value $varValue -Scope 1

        if ($varName -eq 'PULUMI_PASSPHRASE')
        {
            $env:PULUMI_CONFIG_PASSPHRASE = $varValue
        }
    }
}
