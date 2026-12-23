param()
$ErrorActionPreference='Stop'
. (Join-Path (Split-Path $PSScriptRoot -Parent) 'installer\OwnedFiles.ps1')
$artifacts=Get-Item -LiteralPath (Join-Path (Split-Path $PSScriptRoot -Parent) 'artifacts')
if($artifacts.Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Linked test directory'}
$base=Join-Path $artifacts.FullName ('DS5Link-owned-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $base|Out-Null
$checks=0
function Check([bool]$Value,[string]$Message){if(!$Value){throw $Message};$script:checks++}
function Fixture([string]$Name){$folder=Join-Path $base $Name;New-Item -ItemType Directory (Join-Path $folder 'engine') -Force|Out-Null;Set-Content (Join-Path $folder 'app.exe') 'owned';Set-Content (Join-Path $folder 'engine\native.dll') 'owned native';New-AppOwnedManifest $folder;return $folder}
$folder=Fixture 'preserve'
Set-Content (Join-Path $folder 'foreign.txt') 'keep foreign'
New-Item -ItemType Directory (Join-Path $folder 'personal')|Out-Null
Set-Content (Join-Path $folder 'personal\save.dat') 'keep nested'
Set-Content (Join-Path $folder 'engine\native.dll') 'modified by owner'
$plan=Get-AppOwnedRemovalPlan $folder;$result=Remove-AppOwnedFiles $plan
Check (!(Test-Path (Join-Path $folder 'app.exe'))) 'Owned executable remained'
Check ((Get-Content (Join-Path $folder 'foreign.txt') -Raw).Trim() -eq 'keep foreign') 'Foreign file changed'
Check ((Get-Content (Join-Path $folder 'personal\save.dat') -Raw).Trim() -eq 'keep nested') 'Foreign nested file changed'
Check ((Get-Content (Join-Path $folder 'engine\native.dll') -Raw).Trim() -eq 'modified by owner') 'Modified owned file deleted'
Check $result.rootRemaining 'Nonempty root removed'
$clean=Fixture 'clean';$result=Remove-AppOwnedFiles (Get-AppOwnedRemovalPlan $clean);Check (!(Test-Path $clean)) 'Empty application root remained'
foreach($bad in @('..\outside.txt','C:\outside.txt','engine\..\outside.txt','file:stream','engine\\native.dll','engine\native.dll.')){
 $folder=Fixture ('bad-'+$checks);$record=Get-Content (Join-Path $folder 'installed-files.json') -Raw|ConvertFrom-Json;$record.files[0].path=$bad;$record|ConvertTo-Json -Depth 6|Set-Content (Join-Path $folder 'installed-files.json') -Encoding utf8
 $rejected=$false;try{$null=Get-AppOwnedRemovalPlan $folder}catch{$rejected=$true};Check $rejected ('Invalid path accepted: '+$bad);Check (Test-Path (Join-Path $folder 'app.exe')) 'Preflight deleted a file'
}
$folder=Fixture 'duplicate';$record=Get-Content (Join-Path $folder 'installed-files.json') -Raw|ConvertFrom-Json;$record.files+=,$record.files[0];$record|ConvertTo-Json -Depth 6|Set-Content (Join-Path $folder 'installed-files.json') -Encoding utf8
$rejected=$false;try{$null=Get-AppOwnedRemovalPlan $folder}catch{$rejected=$true};Check $rejected 'Duplicate owned entry accepted'
# Keep one empty junction fixture apart from disposable mock installations.
$links=Join-Path $artifacts.FullName 'ownership-junction-test'
if(!(Test-Path -LiteralPath $links)){New-Item -ItemType Directory -Path $links|Out-Null}
if((Get-Item -LiteralPath $links -Force).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Linked test root'}
$outside=Join-Path $links 'outside'
if(!(Test-Path -LiteralPath $outside)){New-Item -ItemType Directory -Path $outside|Out-Null}
if((Get-Item -LiteralPath $outside -Force).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Linked test target'}
$junction=Join-Path $links 'linked'
if(!(Test-Path -LiteralPath $junction)){New-Item -ItemType Junction -Path $junction -Value $outside|Out-Null}
$item=Get-Item -LiteralPath $junction -Force
if($item.LinkType -ne 'Junction' -or [string]$item.Target -ne $outside){throw 'Invalid test junction'}
$rejected=$false;try{$null=Assert-AppOwnedPath $links 'linked\victim.txt'}catch{$rejected=$_.Exception.Message -like 'Refusing linked application path:*'}
Check $rejected 'Junction accepted'
Write-Output "$checks ownership-removal checks passed"

$ledger=Join-Path $base 'backups.json';$installRoot=Join-Path $base 'DS5Link'
$firstBackup=Fixture ('DS5Link.backup-'+[guid]::NewGuid().ToString('N'))
Update-AppBackupRetention $installRoot $ledger $firstBackup
$secondBackup=Fixture ('DS5Link.backup-'+[guid]::NewGuid().ToString('N'))
Update-AppBackupRetention $installRoot $ledger $secondBackup
Check (!(Test-Path -LiteralPath $firstBackup)) 'Old managed backup survived retention'
Check (Test-Path -LiteralPath $secondBackup) 'Latest backup was removed'
Update-AppBackupRetention $installRoot $ledger $secondBackup
Check (Test-Path -LiteralPath (Join-Path $secondBackup 'app.exe')) 'Repeated retention deleted the rollback copy'
$savedLedger=Get-Content -LiteralPath $ledger -Raw
$records=@($savedLedger|ConvertFrom-Json)+@(@{path=(Join-Path $base 'unrelated');manifestHash='invalid'})
ConvertTo-Json -InputObject $records -Depth 5|Set-Content -LiteralPath $ledger -Encoding utf8
$rejected=$false;try{Update-AppBackupRetention $installRoot $ledger '' 0}catch{$rejected=$true}
Check ($rejected -and (Test-Path -LiteralPath (Join-Path $secondBackup 'app.exe'))) 'Invalid ledger caused partial deletion'
Set-Content -LiteralPath $ledger -Value $savedLedger -Encoding utf8
Set-Content (Join-Path $secondBackup 'foreign.txt') 'preserve'
Update-AppBackupRetention $installRoot $ledger '' 0
Check (Test-Path (Join-Path $secondBackup 'foreign.txt')) 'Backup cleanup removed foreign data'
Write-Output 'Backup retention: retries, preflight, newest retained, older owned files removed, foreign data preserved'
$resolved=(Resolve-Path -LiteralPath $base).ProviderPath
if([IO.Path]::GetDirectoryName($resolved) -ne $artifacts.FullName -or [IO.Path]::GetFileName($resolved) -notmatch '^DS5Link-owned-[a-f0-9]{32}$'){throw 'Unexpected test directory'}
$items=@(Get-Item -LiteralPath $resolved -Force)+@(Get-ChildItem -LiteralPath $resolved -Recurse -Force)
foreach($item in $items){
 if($item.Attributes -band [IO.FileAttributes]::ReparsePoint -or !$item.FullName.StartsWith($resolved,[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected test path'}
 if(!$item.PSIsContainer){$handle=[IO.File]::Open($item.FullName,'Open','Read','None');$handle.Dispose()}
}
if(Get-Process | Where-Object {$_.Path -and $_.Path.StartsWith($resolved+'\',[StringComparison]::OrdinalIgnoreCase)}){throw 'Test directory in use'}
$bytes=($items | Where-Object {!$_.PSIsContainer} | Measure-Object Length -Sum).Sum
Remove-Item -LiteralPath $resolved -Recurse -Force
Write-Output "Removed $bytes bytes of temporary ownership fixtures"
