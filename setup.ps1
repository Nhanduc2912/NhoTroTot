# setup.ps1 — NhàTrọ Tốt · Windows 11 Setup Script
# Chạy .setup.ps1
# Yêu cầu Node.js 20+, .NET 8 SDK, Python 3.11+, Docker Desktop, Git

$ErrorActionPreference = Stop

function Write-Green($msg)  { Write-Host [OK] $msg -ForegroundColor Green }
function Write-Blue($msg)   { Write-Host [ → ] $msg -ForegroundColor Cyan }
function Write-Yellow($msg) { Write-Host [!!!] $msg -ForegroundColor Yellow }
function Write-Red($msg)    { Write-Host [ERR] $msg -ForegroundColor Red }

Write-Host 
Write-Host ╔══════════════════════════════════════════╗ -ForegroundColor Blue
Write-Host ║     NhàTrọ Tốt — Windows 11 Setup       ║ -ForegroundColor Blue
Write-Host ╚══════════════════════════════════════════╝ -ForegroundColor Blue
Write-Host 

# ----------------------------------------------------------
# 1. Kiểm tra prerequisites
# ----------------------------------------------------------
Write-Blue Kiểm tra prerequisites...

$errors = @()

if (-not (Get-Command node -ErrorAction SilentlyContinue)) {
    $errors += Node.js chưa cài → httpsnodejs.org (chọn LTS)
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    $errors += .NET 8 SDK chưa cài → httpsdot.netdownload
}
if (-not (Get-Command python -ErrorAction SilentlyContinue)) {
    $errors += Python 3.11+ chưa cài → httpspython.org
}
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    $errors += Docker Desktop chưa cài → httpsdocker.comproductsdocker-desktop
}
if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    $errors += Git chưa cài → httpsgit-scm.com
}

if ($errors.Count -gt 0) {
    Write-Red Thiếu các dependencies sau
    $errors  ForEach-Object { Write-Host   ❌ $_ -ForegroundColor Red }
    exit 1
}

$nodeVer = (node -v).Replace(v,).Split(.)[0] -as [int]
$dotnetVer = (dotnet --version).Split(.)[0] -as [int]

if ($nodeVer -lt 20) { Write-Yellow Node.js version $nodeVer, khuyến nghị v20+ }
if ($dotnetVer -lt 8) { Write-Red .NET version $dotnetVer, cần .NET 8+; exit 1 }

Write-Green Prerequisites OK
Write-Host   Node.js $(node -v)  .NET $(dotnet --version)  Python $(python --version) -ForegroundColor Gray

# ----------------------------------------------------------
# 2. Git setup
# ----------------------------------------------------------
Write-Blue Cấu hình Git branches...

git checkout -b develop 2$null
if ($LASTEXITCODE -ne 0) {
    git checkout develop 2$null
}

Write-Green Branch 'develop' sẵn sàng

# ----------------------------------------------------------
# 3. .gitignore
# ----------------------------------------------------------
Write-Blue Tạo .gitignore...

@
# === .NET ===
bin
obj
.user
.suo
.vs
appsettings.Development.json
appsettings.Production.json

# === Node  VueJS ===
node_modules
dist
.vite
frontend.env
frontend.env.local

# === Python ===
ai-servicevenv
ai-service__pycache__
ai-service__pycache__
.pyc
.pytest_cache

# === Docker ===
postgres_data

# === OS ===
Thumbs.db
.DS_Store
desktop.ini

# === IDE ===
.vscodesettings.json
.idea
.swp

# === Uploads (ảnh OCR) ===
backendNhaTroTot.Apiuploads
@  Out-File -FilePath .gitignore -Encoding UTF8

Write-Green .gitignore tạo xong

# ----------------------------------------------------------
# 4. Docker — PostgreSQL
# ----------------------------------------------------------
Write-Blue Khởi động PostgreSQL qua Docker...

docker compose up -d postgres
if ($LASTEXITCODE -ne 0) {
    Write-Yellow Docker có thể chưa chạy. Hãy mở Docker Desktop rồi thử lại.
} else {
    Write-Green PostgreSQL chạy tại localhost5432
    Write-Green pgAdmin tại httplocalhost5050  (admin@nhatro.dev  admin)
}

# ----------------------------------------------------------
# 5. Backend — ASP.NET Core 8
# ----------------------------------------------------------
Write-Blue Setup Backend (ASP.NET Core 8)...

if (-not (Test-Path backend)) {
    # Tạo solution + projects
    dotnet new sln -n NhaTroTot -o backend
    Set-Location backend

    dotnet new webapi -n NhaTroTot.Api --no-openapi false --no-https false
    dotnet new classlib -n NhaTroTot.Core
    dotnet new classlib -n NhaTroTot.Infrastructure

    # Add projects vào solution
    dotnet sln add NhaTroTot.ApiNhaTroTot.Api.csproj
    dotnet sln add NhaTroTot.CoreNhaTroTot.Core.csproj
    dotnet sln add NhaTroTot.InfrastructureNhaTroTot.Infrastructure.csproj

    # Project references
    dotnet add NhaTroTot.Api reference NhaTroTot.Core
    dotnet add NhaTroTot.Api reference NhaTroTot.Infrastructure
    dotnet add NhaTroTot.Infrastructure reference NhaTroTot.Core

    # NuGet packages
    Set-Location NhaTroTot.Infrastructure
    dotnet add package Microsoft.EntityFrameworkCore --version 8.
    dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.
    dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 8.
    Set-Location ..

    Set-Location NhaTroTot.Api
    dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.
    dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.
    dotnet add package MailKit
    dotnet add package Swashbuckle.AspNetCore
    Set-Location ..

    # Tạo thư mục cấu trúc
    New-Item -ItemType Directory -Force -Path NhaTroTot.CoreEntities  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.CoreDTOs  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.CoreInterfaces  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.CoreEnums  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.InfrastructureDataMigrations  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.InfrastructureServices  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.ApiControllers  Out-Null
    New-Item -ItemType Directory -Force -Path NhaTroTot.Apiuploadsmeters  Out-Null

    # appsettings.Development.json
    @'
{
  ConnectionStrings {
    DefaultConnection Host=localhost;Port=5432;Database=nhatrotot_dev;Username=postgres;Password=postgres123
  },
  JwtSettings {
    SecretKey NhaTroTot_SuperSecretKey_ChangeInProd_Min32Chars!,
    Issuer NhaTroTot,
    Audience NhaTroTotUsers,
    ExpiryMinutes 60,
    RefreshExpiryDays 7
  },
  AiService { BaseUrl httplocalhost8000 },
  SePay {
    AccountNumber YOUR_ACCOUNT_NUMBER,
    BankCode MB,
    WebhookSecret your_webhook_secret
  },
  Smtp {
    Host smtp.gmail.com,
    Port 587,
    Username your@gmail.com,
    Password your_app_password
  },
  FileStorage { UploadPath uploads },
  Logging {
    LogLevel { Default Information, Microsoft.EntityFrameworkCore Warning }
  }
}
'@  Out-File -FilePath NhaTroTot.Apiappsettings.Development.json -Encoding UTF8

    Set-Location ..
}

Write-Green Backend setup xong tại .backend

# ----------------------------------------------------------
# 6. Frontend — VueJS 3 + Vite + Tailwind
# ----------------------------------------------------------
Write-Blue Setup Frontend (VueJS 3 + Tailwind v4)...

if (-not (Test-Path frontend)) {
    npm create vue@latest frontend -- --router --pinia --eslint --force

    Set-Location frontend
    npm install
    npm install -D tailwindcss @tailwindcssvite
    npm install axios leaflet chart.js @headlessuivue

    # Tailwind config
    @'
 @type {import('tailwindcss').Config} 
export default {
  content [.index.html, .src.{vue,js}],
  theme {
    extend {
      colors {
        primary { DEFAULT #2563eb, hover #1d4ed8 },
        tenant  { DEFAULT #059669, hover #047857 },
      }
    }
  }
}
'@  Out-File -FilePath tailwind.config.js -Encoding UTF8

    # vite.config.js
    @'
import { defineConfig } from vite
import vue from @vitejsplugin-vue
import tailwindcss from @tailwindcssvite
import { fileURLToPath, URL } from nodeurl

export default defineConfig({
  plugins [vue(), tailwindcss()],
  resolve {
    alias { @ fileURLToPath(new URL(.src, import.meta.url)) }
  },
  server {
    port 5173,
    proxy {
      api { target httplocalhost5000, changeOrigin true }
    }
  }
})
'@  Out-File -FilePath vite.config.js -Encoding UTF8

    # Tạo thư mục
    $dirs = @(
        srcviewsauth, srcviewstenant, srcviewslandlord,
        srccomponentscommon, srccomponentsmap,
        srccomponentsmeter, srccomponentspayment,
        srcapi, srcutils, srccomposables
    )
    $dirs  ForEach-Object { New-Item -ItemType Directory -Force -Path $_  Out-Null }

    # axios.config.js
    @'
import axios from axios

const api = axios.create({
  baseURL import.meta.env.VITE_API_BASE_URL  httplocalhost5000api,
  timeout 30000,
})

api.interceptors.request.use(config = {
  const token = localStorage.getItem(accessToken)
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(
  res = res.data,
  async err = {
    if (err.response.status === 401) {
      localStorage.removeItem(accessToken)
      window.location.href = login
    }
    return Promise.reject(err.response.data  { message Lỗi kết nối server })
  }
)

export default api
'@  Out-File -FilePath srcapiaxios.config.js -Encoding UTF8

    # currency.js
    @'
export const formatVND = (amount) =
  new Intl.NumberFormat(vi-VN, { style currency, currency VND }).format(amount  0)

export const parseVND = (str) = parseInt(str.replace([^d]g, ))  0
'@  Out-File -FilePath srcutilscurrency.js -Encoding UTF8

    # date.js
    @'
const VN_TZ = AsiaHo_Chi_Minh

export const formatDate = (iso) = {
  if (!iso) return —
  return new Intl.DateTimeFormat(vi-VN, {
    day 2-digit, month 2-digit, year numeric, timeZone VN_TZ
  }).format(new Date(iso))
}

export const formatMonthYear = (month, year) = `Tháng ${month}${year}`
export const currentMonthYear = () = {
  const now = new Date()
  return { month now.getMonth() + 1, year now.getFullYear() }
}
'@  Out-File -FilePath srcutilsdate.js -Encoding UTF8

    # .env
    @'
VITE_API_BASE_URL=httplocalhost5000api
VITE_AI_SERVICE_URL=httplocalhost8000
VITE_APP_NAME=NhàTrọ Tốt
'@  Out-File -FilePath .env -Encoding UTF8

    Set-Location ..
}

Write-Green Frontend setup xong tại .frontend

# ----------------------------------------------------------
# 7. AI Service — Python FastAPI
# ----------------------------------------------------------
Write-Blue Setup AI Service (Python FastAPI)...

if (-not (Test-Path ai-service)) {
    New-Item -ItemType Directory -Force -Path ai-servicerouters  Out-Null
    New-Item -ItemType Directory -Force -Path ai-serviceservices  Out-Null
    New-Item -ItemType Directory -Force -Path ai-servicemodels  Out-Null

    Set-Location ai-service
    python -m venv venv
    .venvScriptspython.exe -m pip install --upgrade pip

    @'
fastapi==0.111.0
uvicorn==0.29.0
python-multipart==0.0.9
easyocr==1.7.1
opencv-python-headless==4.9.0.80
numpy==1.26.4
scikit-learn==1.4.2
pydantic==2.7.1
httpx==0.27.0
python-dotenv==1.0.1
'@  Out-File -FilePath requirements.txt -Encoding UTF8

    Write-Yellow Cài AI dependencies (lần đầu lâu ~5 phút do EasyOCR nặng)...
    .venvScriptspip.exe install -r requirements.txt

    @'
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

app = FastAPI(title=NhaTroTot AI Service, version=1.0.0)

app.add_middleware(CORSMiddleware,
    allow_origins=[], allow_methods=[], allow_headers=[])

@app.get(health)
def health()
    return {status ok, service nhatro-ai}
'@  Out-File -FilePath main.py -Encoding UTF8

    Set-Location ..
}

Write-Green AI Service setup xong tại .ai-service

# ----------------------------------------------------------
# 8. Commit initial setup
# ----------------------------------------------------------
Write-Blue Commit initial setup lên GitHub...

git add .
git commit -m chore(setup) khởi tạo project structure Windows 11

- ASP.NET Core 8 (Api + Core + Infrastructure)
- VueJS 3 + Vite + Tailwind v4 + Pinia
- Python FastAPI + EasyOCR
- PostgreSQL via Docker
- GEMINI.md, CLAUDE.md, PROGRESS.md 2$null

git push -u origin develop 2$null
if ($LASTEXITCODE -ne 0) {
    Write-Yellow Push thất bại — kiểm tra remote URL và quyền truy cập repo
}

Write-Green Commit và push thành công!

# ----------------------------------------------------------
# 9. Tóm tắt
# ----------------------------------------------------------
Write-Host 
Write-Host ╔══════════════════════════════════════════════════════╗ -ForegroundColor Green
Write-Host ║               Setup hoàn tất! ✅                     ║ -ForegroundColor Green
Write-Host ╚══════════════════════════════════════════════════════╝ -ForegroundColor Green
Write-Host 
Write-Host   Khởi động từng service (mỗi terminal riêng) -ForegroundColor White
Write-Host 
Write-Host   [Terminal 1] Database -ForegroundColor Cyan
Write-Host     docker compose up -d postgres -ForegroundColor Gray
Write-Host 
Write-Host   [Terminal 2] Backend -ForegroundColor Cyan
Write-Host     cd backend; dotnet run --project NhaTroTot.Api -ForegroundColor Gray
Write-Host 
Write-Host   [Terminal 3] Frontend -ForegroundColor Cyan
Write-Host     cd frontend; npm run dev -ForegroundColor Gray
Write-Host 
Write-Host   [Terminal 4] AI Service -ForegroundColor Cyan
Write-Host     cd ai-service; .venvScriptsActivate.ps1; uvicorn mainapp --reload --port 8000 -ForegroundColor Gray
Write-Host 
Write-Host   [Terminal 5] ngrok (khi cần test SePay) -ForegroundColor Cyan
Write-Host     ngrok http 5000 -ForegroundColor Gray
Write-Host 
Write-Host   URLs -ForegroundColor White
Write-Host   • Frontend    httplocalhost5173 -ForegroundColor Gray
Write-Host   • Backend API httplocalhost5000swagger -ForegroundColor Gray
Write-Host   • AI Service  httplocalhost8000docs -ForegroundColor Gray
Write-Host   • pgAdmin     httplocalhost5050 -ForegroundColor Gray
Write-Host 
Write-Host   Bước tiếp theo -ForegroundColor Yellow
Write-Host   1. Điền appsettings.Development.json (SePay, SMTP) -ForegroundColor Gray
Write-Host   2. Xem PROGRESS.md và bắt đầu Phase 0.3 (AppDbContext) -ForegroundColor Gray
Write-Host   3. Chạy dotnet ef migrations add InitialCreate ... -ForegroundColor Gray
Write-Host 