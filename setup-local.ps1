# 本機開發一鍵設定（Windows PowerShell）
# 使用方式：在專案根目錄執行 .\setup-local.ps1

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Set-Location $Root

Write-Host "=== CompanyAPP 本機環境設定 ===" -ForegroundColor Cyan
Write-Host "專案根目錄: $Root"

function Assert-Command($Name) {
    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        Write-Host "找不到指令: $Name" -ForegroundColor Red
        Write-Host "請先安裝後再執行此腳本。" -ForegroundColor Yellow
        exit 1
    }
}

Assert-Command "dotnet"
Assert-Command "node"
Assert-Command "npm"

$nodeVer = (& node -v).TrimStart("v")
$parts = $nodeVer.Split(".")
$major = [int]$parts[0]
$minor = [int]$parts[1]
if (-not (($major -gt 20) -or ($major -eq 20 -and $minor -ge 19))) {
    Write-Host "本機 Node 是 $nodeVer，前端至少要 20.19（建議 22 LTS）。" -ForegroundColor Red
    Write-Host "請到 https://nodejs.org 安裝 LTS 後重開終端機。" -ForegroundColor Yellow
    exit 1
}

Write-Host "`n[1/4] 信任本機 HTTPS 開發憑證..." -ForegroundColor Cyan
dotnet dev-certs https --trust | Out-Host

Write-Host "`n[2/5] 還原 .NET 套件..." -ForegroundColor Cyan
dotnet restore "$Root\CompanyAPP.sln"

Write-Host "`n[3/5] 本機 JWT 金鑰（user-secrets，不進 git）..." -ForegroundColor Cyan
$csproj = "$Root\CompanyAPP\CompanyAPP.csproj"
$secrets = & dotnet user-secrets list --project $csproj 2>$null
if ($secrets -match "JwtSettings:Key") {
    Write-Host "已有 JwtSettings:Key"
} else {
    $bytes = New-Object byte[] 32
    [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
    $key = [Convert]::ToBase64String($bytes)
    dotnet user-secrets set "JwtSettings:Key" $key --project $csproj | Out-Host
}

Write-Host "`n[4/5] 安裝前端套件..." -ForegroundColor Cyan
Set-Location "$Root\company-frontend"
npm install

Write-Host "`n[5/5] 完成" -ForegroundColor Green
Set-Location $Root

Write-Host @"

接下來請開兩個終端機：

  終端機 1（後端）:
    cd CompanyAPP
    dotnet run

  終端機 2（前端）:
    cd company-frontend
    npm run dev

然後開啟: http://localhost:5173
預設管理員: admin@default.com / Admin123!

測試：
    dotnet test CompanyAPP.sln
    cd company-frontend; npm run lint

之後若要同步最新程式碼:
    git pull origin main

"@ -ForegroundColor Yellow
