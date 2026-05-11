# .agent-skills/git-workflow.md — Auto-Commit Workflow

## Repo

https://github.com/Nhanduc2912/NhoTroTot  
Branch làm việc: `develop`

---

## Quy tắc bắt buộc cho AI Agent

### 1. LUÔN commit sau khi xong 1 task

```powershell
# Chạy từ root của repo (C:\Projects\NhoTroTot\ hoặc tương đương)
git add .
git commit -m "<type>(<scope>): <mô tả>"
git push origin develop
```

Sau đó cập nhật PROGRESS.md:

```powershell
# Lấy commit hash vừa tạo
$hash = git rev-parse --short HEAD
Write-Host "Commit: $hash"
# → Điền hash này vào cột "Commit" của task trong PROGRESS.md
```

### 2. Commit message format

```
<type>(<scope>): <mô tả ngắn bằng tiếng Việt>

[body tuỳ chọn — giải thích chi tiết nếu cần]
```

**Types:**
| Type | Dùng khi |
|---|---|
| `feat` | Thêm tính năng mới |
| `fix` | Sửa bug |
| `chore` | Migration, cài package, config |
| `docs` | Cập nhật PROGRESS.md, README |
| `refactor` | Tái cấu trúc code không thêm feature |
| `test` | Thêm unit test |
| `style` | Sửa giao diện, CSS, Tailwind |

**Scopes:**
`auth` | `rooms` | `properties` | `tenants` | `contracts` | `meters` | `invoices` | `payments` | `ocr` | `matching` | `reports` | `tickets` | `db` | `frontend` | `backend` | `ai-service` | `setup` | `progress`

**Ví dụ thực tế:**

```
feat(auth): thêm API đăng ký và đăng nhập JWT
feat(rooms): CRUD phòng + filter theo quận và giá
fix(invoice): sửa làm tròn tiền sai khi chỉ số điện = 0
chore(db): migration AddPaymentsTable
feat(ocr): endpoint nhận ảnh và trả về chỉ số điện
feat(frontend): MeterView nhập chỉ số + tích hợp OCR
docs(progress): đánh dấu xong Phase 1 Auth
```

---

## Checklist trước khi commit

```
[ ] Code chạy được (không lỗi build/runtime)
[ ] Không commit file secrets (appsettings.Development.json, .env)
[ ] Không commit thư mục: bin/, obj/, node_modules/, venv/, uploads/
[ ] Migration đã được apply thành công
[ ] PROGRESS.md đã cập nhật task vừa xong
```

---

## Script commit nhanh (PowerShell function)

Thêm vào PowerShell profile (`$PROFILE`) để dùng tiện:

```powershell
function Commit-Feature {
    param(
        [string]$Type = "feat",
        [string]$Scope,
        [string]$Message
    )
    git add .
    $commitMsg = if ($Scope) { "${Type}(${Scope}): ${Message}" } else { "${Type}: ${Message}" }
    git commit -m $commitMsg
    git push origin develop
    $hash = git rev-parse --short HEAD
    Write-Host "✅ Pushed: $commitMsg" -ForegroundColor Green
    Write-Host "   Hash: $hash — nhớ cập nhật PROGRESS.md!" -ForegroundColor Yellow
}

# Dùng:
# Commit-Feature -Type feat -Scope auth -Message "thêm refresh token endpoint"
# Commit-Feature -Type chore -Scope db -Message "migration AddRoommateProfiles"
```

---

## Branch strategy

```
main ──────────────────────────────── (chỉ merge khi nộp đồ án)
  └── develop ←──── AI agent làm việc ở đây
        └── feature/xxx (chỉ khi task quá lớn > 3 ngày)
```

**AI agent KHÔNG push lên `main`.**

---

## Xử lý khi push bị lỗi

```powershell
# Lỗi: "rejected — non-fast-forward"
git pull origin develop --rebase
git push origin develop

# Lỗi: "Authentication failed"
# → Dùng Personal Access Token thay password:
# GitHub → Settings → Developer Settings → Personal Access Tokens → Generate
git remote set-url origin https://<USERNAME>:<TOKEN>@github.com/Nhanduc2912/NhoTroTot.git

# Lỗi: push lên branch sai
git push origin HEAD:develop
```

---

## Cập nhật PROGRESS.md sau commit

Sau mỗi commit, agent TỰ ĐỘNG cập nhật PROGRESS.md:

```markdown
Trước:
| 1.2 | API: POST /auth/register, POST /auth/login (JWT) | [ ] | — | — | — |

Sau:
| 1.2 | API: POST /auth/register, POST /auth/login (JWT) | [x] | a3f9c21 | 2024-01-15 | Dùng ASP.NET Identity + JWT Bearer |
```

Và cập nhật bảng tổng quan:

```markdown
| Phase 1 — Auth & Core Models | 5 | 1 | 20% |
```

---

## Báo cáo sau mỗi task (agent output)

```
✅ Hoàn thành: [tên task]
📁 Files đã thay đổi: [danh sách]
🔨 Commit: [hash] — [message]
📊 PROGRESS.md: đã cập nhật
⏭️  Task tiếp theo: [Phase X.Y — tên task]
```
