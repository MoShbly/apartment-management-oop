# Publishes the verified local source and original Git history to the student's PRIVATE GitHub repository.
# This is a development snapshot until licensed DevExpress and interactive GUI verification are complete.
[CmdletBinding()]
param(
    [switch]$PublishDevelopmentSnapshot
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$owner = 'MoShbly'
$name = 'apartment-management-oop'
$repo = "$owner/$name"
if (-not $PublishDevelopmentSnapshot) {
    throw 'Explicit approval required: rerun with -PublishDevelopmentSnapshot to publish a private development snapshot, not final delivery.'
}
$ghCommand = Get-Command gh.exe -ErrorAction SilentlyContinue
$gh = if ($ghCommand) { $ghCommand.Source } else { Join-Path $env:ProgramFiles 'GitHub CLI\gh.exe' }
if (-not (Test-Path -LiteralPath $gh)) { throw 'GitHub CLI not found.' }
if (-not (Test-Path -LiteralPath (Join-Path $root 'ApartmentManagement.sln'))) { throw 'Project root not verified.' }

function Invoke-Git {
    param([string[]]$Arguments)
    & git @Arguments
    if ($LASTEXITCODE -ne 0) { throw "git command failed (exit $LASTEXITCODE): $($Arguments[0])" }
}
function Invoke-Gh {
    param([string[]]$Arguments)
    & $gh @Arguments
    if ($LASTEXITCODE -ne 0) { throw "GitHub CLI command failed (exit $LASTEXITCODE): $($Arguments[0])" }
}

Push-Location $root
try {
    $login = (& $gh api user --jq '.login')
    if ($LASTEXITCODE -ne 0 -or "$login".Trim() -ine $owner) {
        throw "GitHub identity could not be verified as $owner. Authenticate with gh auth login before continuing."
    }
    $branch = (& git branch --show-current).Trim()
    if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($branch)) { throw 'No active Git branch.' }
    $before = (& git rev-parse HEAD).Trim()
    if ($LASTEXITCODE -ne 0) { throw 'No existing commit.' }
    $originalCount = [int](& git rev-list --count HEAD)
    if ($originalCount -lt 12) { throw 'Original history not present; do not create a new history.' }
    if (@(& git diff --cached --name-only).Count -ne 0) { throw 'Existing staged changes found. Review them before running this script.' }

    # Refuse an unrelated remote. Do not overwrite remote configuration or force-push.
    $remotes = @(& git remote)
    if ($remotes.Count -gt 0) {
        if ($remotes -notcontains 'origin') { throw 'Existing remote is not named origin. Inspect it manually.' }
        $existing = (& git remote get-url origin).Trim()
        $allowed = @("https://github.com/$repo.git", "https://github.com/$repo", "git@github.com:$repo.git")
        if ($allowed -notcontains $existing) { throw 'The origin URL points to a different repository. No changes made.' }
    }

    # Confirm repository visibility/ownership before transmitting source.
    # gh repo view returns 404 when the repository doesn't exist; other failures are blockers.
    $priorPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = 'Continue'
        $view = & $gh repo view $repo --json owner,name,visibility,url 2>&1
        $viewExit = $LASTEXITCODE
    } finally {
        $ErrorActionPreference = $priorPreference
    }
    if ($viewExit -eq 0) {
        $meta = ($view -join [Environment]::NewLine) | ConvertFrom-Json
        if ($meta.owner.login -ine $owner -or $meta.name -ine $name -or $meta.visibility -ne 'PRIVATE') {
            throw 'Existing repository is not the verified private target.'
        }
    } elseif (($view -join ' ') -notmatch '(?i)(HTTP 404|Could not resolve to a Repository|not found)') {
        throw 'Cannot verify destination repository. Check GitHub authentication/connectivity.'
    } elseif ($remotes.Count -gt 0) {
        throw 'An origin exists but the destination is not accessible. Inspect it manually.'
    }

    # Explicit project paths only. Unrelated shell-script file mode changes are not staged.
    Invoke-Git @('add','--','.gitignore','README.md','docs','report','src/ApartmentManagement.Desktop','scripts/validate-windows-devexpress.ps1','scripts/publish-private-github.ps1')
    $staged = @(& git diff --cached --name-only --diff-filter=ACMR)
    $blocked = @($staged | Where-Object {
        $_ -match '(?i)(^|/)(\.env($|\.)|nuget\.config$|secrets\.json$|credentials\.json$|DevExpress[_\.]License)' -or
        $_ -match '(?i)\.(pfx|p12|pem|key|licx|db|sqlite|sqlite3|db-wal|db-shm)$' -or
        $_ -match '(?i)(^|/)(bin|obj|__pycache__)/'
    })
    if ($blocked.Count -gt 0) { throw 'Potential private/build files staged. Review git status; nothing uploaded.' }
    Invoke-Git @('diff','--cached','--check')
    & git diff --cached --quiet
    if ($LASTEXITCODE -eq 1) {
        Invoke-Git @('commit','-m','feat: refine desktop UI and prepare academic delivery','-m','AI-assisted code and documentation. Standard WinForms build and 379 tests passed; licensed DevExpress and interactive GUI verification remain pending.')
    } elseif ($LASTEXITCODE -ne 0) { throw 'Could not inspect staged changes.' }

    if ($viewExit -ne 0) {
        Invoke-Gh @('repo','create',$repo,'--private','--source=.','--remote=origin','--description','C# OOP apartment management system; development snapshot')
    } elseif ($remotes.Count -eq 0) {
        # Existing destination must be empty or a compatible ancestor; git push rejects divergent history.
        Invoke-Git @('remote','add','origin',"https://github.com/$repo.git")
    }
    $verifiedMeta = (Invoke-Gh @('repo','view',$repo,'--json','owner,name,visibility,url') | Out-String) | ConvertFrom-Json
    if ($verifiedMeta.owner.login -ine $owner -or $verifiedMeta.name -ine $name -or $verifiedMeta.visibility -ne 'PRIVATE') {
        throw 'Private repository verification failed. No source push performed.'
    }
    Invoke-Gh @('auth','setup-git','--hostname','github.com')
    Invoke-Git @('push','-u','origin',"HEAD:refs/heads/$branch")
    $local = (& git rev-parse HEAD).Trim()
    $remoteLine = (& git ls-remote --heads origin "refs/heads/$branch")
    if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($remoteLine)) { throw 'Could not verify remote head.' }
    $remote = ($remoteLine -split '\s+')[0]
    if ($local -ne $remote) { throw 'Remote/local commit mismatch.' }
    Write-Host "VERIFIED PRIVATE REPOSITORY: $($verifiedMeta.url)"
    Write-Host "Branch: $branch | Commit: $local | Original HEAD: $before"
    Write-Host "Original commits preserved: $originalCount"
    Write-Host 'Development snapshot only; DevExpress and complete validation still required.'
} finally {
    Pop-Location
}
