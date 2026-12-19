param([switch]$Installer)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
New-Item -ItemType Directory -Force -Path '.tools','dist' | Out-Null

function Get-BuildPackage([string]$Id, [string]$Version, [string]$Sha256) {
    $archive = ".tools\$Id-$Version.zip"
    if (!(Test-Path -LiteralPath $archive)) {
        Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/$Id/$Version/$Id.$Version.nupkg" -OutFile $archive -UseBasicParsing
    }
    if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $Sha256) {
        throw "Invalid checksum for $Id"
    }
    Expand-Archive -LiteralPath $archive -DestinationPath ".tools\$Id" -Force
}

Get-BuildPackage mqttnet 4.3.7.1207 D574570FD2B3B538891968CE8CD05678FDBA395DFF8DB0995854ADEC6B79637C
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$refs = @('/nologo','/codepage:65001','/optimize+','/win32icon:assets\A1Filament.ico',
          '/resource:src\layers.py,layers.py','/r:.tools\mqttnet\lib\net48\MQTTnet.dll',
          '/resource:.tools\mqttnet\lib\net48\MQTTnet.dll,MQTTnet.dll',
          '/r:System.Web.Extensions.dll','/r:System.Security.dll','.\src\A1Filament.cs')
& $compiler /target:winexe /out:dist\A1Filament.exe @refs
if ($LASTEXITCODE) { throw "Build failed" }
& $compiler /target:exe /main:Checks /out:.tools\Checks.exe @refs .\tests\Checks.cs
if ($LASTEXITCODE) { throw "Test build failed" }
Copy-Item .tools\mqttnet\lib\net48\MQTTnet.dll .tools\MQTTnet.dll -Force
& .\.tools\Checks.exe
if ($LASTEXITCODE) { throw "Tests failed" }

if ($Installer) {
    Get-BuildPackage tools.innosetup 6.7.3 F780898E402FF80612CC8D9FCB8C6E02932BD1CB4C900FFDAA31F9341CFB49F4
    & .\.tools\tools.innosetup\tools\ISCC.exe /Qp .\setup\A1Filament.iss
    if ($LASTEXITCODE) { throw "Installer build failed" }
}

