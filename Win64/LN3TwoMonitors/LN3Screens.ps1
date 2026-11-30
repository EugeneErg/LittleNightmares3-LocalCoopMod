# Little Nightmares III on any two monitors (LN3Couch). Does not change Windows settings.
#   -Scale 0.75  render smaller and stretch (faster, softer); default 1 = no stretching
#   -RayTracing  keep ray tracing on (off by default: the game seemed to crash with it)
#   -Bars        keep black bars (nothing is cropped)
#   -Swap        swap the players' monitors
#   -Max         render at the size of the larger monitor
#   -CheckOnly   only print what would be done
param([double]$Scale = 1, [switch]$Swap, [switch]$Max, [switch]$CheckOnly, [switch]$RayTracing, [switch]$Bars)
$ErrorActionPreference = 'Stop'
$log = Join-Path $PSScriptRoot 'LN3Screens.log'
Set-Content -Path $log -Value (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') -Encoding UTF8
function Say($s) { $l = (Get-Date -Format 'HH:mm:ss ') + $s; Write-Host $l; Add-Content -Path $log -Value $l -Encoding UTF8 }
function Stop-Here($s) { Say $s; if (-not ($CheckOnly)) { [void](Read-Host 'Press Enter to close') }; exit 1 }
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type -TypeDefinition ([IO.File]::ReadAllText((Join-Path $PSScriptRoot 'LN3Screens.cs'), [Text.Encoding]::UTF8)) -ReferencedAssemblies System.Windows.Forms, System.Drawing
[void][Native]::SetProcessDpiAwarenessContext([IntPtr](-4)); [void][Native]::SetThreadDpiAwarenessContext([IntPtr](-4))

$mons = @([Native]::Monitors())
$mons | ForEach-Object { Say ("monitor {0}x{1} at {2},{3}{4}" -f $_.m.W, $_.m.H, $_.m.l, $_.m.t, $(if ($_.f -band 1) { ' (primary)' } else { '' })) }
$main = $mons | Where-Object { $_.f -band 1 } | Select-Object -First 1
$other = $mons | Where-Object { -not ($_.f -band 1) } | Sort-Object { $_.m.W * $_.m.H } -Descending | Select-Object -First 1
if ($null -eq $other) { Stop-Here 'Only one monitor found. Check that the desktop is extended, not duplicated (Win+P).' }
$m1 = $main.m; $m2 = $other.m
if ($Swap) { $m1, $m2 = $m2, $m1 }
$size = @($m1, $m2) | Sort-Object { $_.W * $_.H } | Select-Object -First 1
if ($Max) { $size = @($m1, $m2) | Sort-Object { $_.W * $_.H } -Descending | Select-Object -First 1 }
# the game renders each half at Scale of the monitor size
$Scale = [math]::Max(0.4, [math]::Min(1.0, $Scale))
$bw = $size.W; $bh = $size.H
# no bars: the larger width and height; the excess is cropped on the other monitor
if (-not $Bars) { $bw = [math]::Max($m1.W, $m2.W); $bh = [math]::Max($m1.H, $m2.H) }
$w = [int]($bw * $Scale) -band -2; $h = [int]($bh * $Scale) -band -2
Say ("player 1: monitor {0}x{1}; player 2: monitor {2}x{3}; half {4}x{5}" -f $m1.W, $m1.H, $m2.W, $m2.H, $w, $h)
if ($CheckOnly) { exit 0 }

$state = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\ue4ss\Mods\LN3Couch\split_state.txt'))
if (Get-Process LittleNightmaresIII -ErrorAction SilentlyContinue) {
  # the game is already running: attach to it
  Say 'the game is already running, attaching'
} else {
  $exe = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..\..\LittleNightmaresIII.exe'))
  if (-not (Test-Path $exe)) { Stop-Here "Not found: $exe" }
  if (Test-Path $state) { Remove-Item $state }
  $gameArgs = @('-windowed', "-ResX=$($main.m.W)", "-ResY=$($main.m.H)")
  if (-not $RayTracing) { $gameArgs += '-noraytracing' }
  Start-Process $exe -WorkingDirectory (Split-Path $exe) -ArgumentList $gameArgs
  Say ('launch options: ' + ($gameArgs -join ' '))
  Say 'game started'
}
$ctx = New-Object Screens $m1, $m2, $main.m, $w, $h, (-not $Bars), $state, ([Action[string]] { param($s) Say $s })
[System.Windows.Forms.Application]::Run($ctx)
