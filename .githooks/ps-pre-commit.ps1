$ErrorActionPreference = 'Stop'

# Get staged C# files (added, copied, modified or renamed).
$files = @(git diff --cached --name-only --diff-filter=ACMR -- '*.cs')
if ($LASTEXITCODE -ne 0) {
    throw "Failed to get staged files from git (exit code $LASTEXITCODE)."
}

# Nothing to check.
if ($files.Count -eq 0) {
    Write-Host 'No staged C# files to check.'
    exit 0
}

Write-Host "Checking $($files.Count) staged C# file(s)..."

Write-Host 'Checking whitespace...'
$formatArgs = @('format', 'whitespace', 'Microstore.slnx', '--verify-no-changes', '--no-restore', '--include') + $files
& dotnet @formatArgs
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Host 'Checking code style...'
$formatArgs = @('format', 'style', 'Microstore.slnx', '--verify-no-changes', '--no-restore', '--include') + $files
& dotnet @formatArgs
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Host 'Pre-commit checks passed.'
