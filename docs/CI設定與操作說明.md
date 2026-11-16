# HealthTracker CI 設定與操作說明

最後更新：2026-11-16

本文記錄本專案如何接上 GitHub Actions（CI 建置 + 測試，不含 Docker、不含自動部署）。

---

## 1. 目標

每次把程式碼推上 GitHub（或開 PR）後，自動執行：

| Job | 目錄 | 做什麼 |
|-----|------|--------|
| Build & Test API | `api/` + `tests/` | `dotnet restore/build` → `dotnet test` |
| Build MVC | `mvc/` | `dotnet restore` → `dotnet build`（Release） |
| Build & Test Web | `web/` | `npm ci` → `npm test` → `npm run build` |

三個 job **並行**執行；任一個失敗（含測試失敗），整次 CI 視為失敗。

---

## 2. 本機前置（推上 GitHub 前必備）

目前這台機器上 **.NET 8 可建置**；若命令列找不到 `git` / `npm`，請先安裝：

1. **Git for Windows**：https://git-scm.com/download/win  
2. **Node.js LTS（建議 20）**：https://nodejs.org/  
3. 安裝後**重新開啟**終端機，確認：

```powershell
git --version
node --version
npm --version
dotnet --version
```

（本機驗證時：`api`、`mvc` 的 `dotnet build -c Release` 已通過；`web` 需有 `npm` 後再跑 `npm ci` / `npm run build`。）

---

## 3. 已完成的實作內容

### 3.1 `.gitignore`（避免把本機／敏感檔推上去）

已忽略：

- `.cursor/`、`.vs/` 等編輯器目錄
- `api/bin`、`api/obj`、`mvc/bin`、`mvc/obj`、`tests/**/bin|obj`、`TestResults/`
- SQLite：`*.db`、`api/data` 與 `api/Data` 下的 db
- `api/uploads/**`（保留 `.gitkeep`）
- `api/logs/**`、`mvc/logs/**`
- `web/node_modules/`、`web/dist/`

**請勿把真實健康資料、正式 JWT 金鑰、上傳的報告圖片 commit 進 repo。**

### 3.2 單元測試（已接進 CI）

| 範圍 | 位置 | 指令 |
|------|------|------|
| API（xUnit） | `tests/HealthTracker.Api.Tests/` | `dotnet test tests/HealthTracker.Api.Tests` |
| Web（Vitest） | `web/src/domain/*.test.js` | 在 `web/` 執行 `npm test` |

目前覆蓋的是純邏輯（工作日計算、血壓時段、日期／數字格式），先用來練「測試失敗會讓 CI 變紅」。

### 3.3 Workflow 檔案

路徑：`.github/workflows/ci.yml`

重點設定：

- **觸發**：`push` / `pull_request` 到 `main` 或 `master`
- **Runner**：`ubuntu-latest`（GitHub 提供的暫時虛擬機）
- **.NET 版本**：讀根目錄 `global.json`（目前鎖定 .NET 8）
- **Node 版本**：20，並快取 `web/package-lock.json`
- **concurrency**：同一分支新的 push 會取消還在跑的舊 run
- **測試**：API job 跑 `dotnet test`；Web job 在 build 前跑 `npm test`

### 3.4 說明文件

即本檔：`docs/CI設定與操作說明.md`

---

## 4. 你要完成的剩餘步驟（推上 GitHub）

在本機 PowerShell，進入專案目錄：

```powershell
cd D:\01_Project\side
```

### 4.1 初始化 Git（若尚無 `.git`）

```powershell
git init
```

### 4.2 確認還沒有要提交的敏感檔

```powershell
git status
```

確認列表中**沒有**：

- `*.db`
- `api/uploads/lab-reports/...` 底下的圖片
- 含真實密碼／正式 SigningKey 的設定檔

開發用 `appsettings.json` 裡的示範 JWT key（含 `Change-Me`）目前可接受用於 **Private** 練習；若改為公開 repo，請改為環境變數／GitHub Secrets。

### 4.3 第一次提交

```powershell
git add .
git status
git commit -m "chore: add GitHub Actions CI and tighten gitignore"
```

### 4.4 在 GitHub 建立 Private repo

1. 開啟 https://github.com/new
2. Repository name 自訂（例如 `health-tracker`）
3. 選 **Private**
4. **不要**勾選「Add a README」（本機已有程式）
5. Create repository

### 4.5 連接遠端並推送

把下方 `YOUR_USER`、`YOUR_REPO` 換成你的帳號與 repo 名稱：

```powershell
git branch -M main
git remote add origin https://github.com/YOUR_USER/YOUR_REPO.git
git push -u origin main
```

若使用 GitHub CLI：

```powershell
gh auth login
gh repo create YOUR_REPO --private --source=. --remote=origin --push
```

### 4.6 查看 Pipeline 結果

1. 開啟 GitHub 上的 repo
2. 點 **Actions**
3. 應看到 workflow 名稱 **CI**，以及三個 job：Build & Test API / Build MVC / Build & Test Web
4. 點進某次 run 可看每個 step 的 log（checkout → setup → restore/install → test → build）

之後每次 `git push`，都會再跑一次。

---

## 5. Pipeline 整體怎麼運作（對照實作）

```text
本機 git push
    ↓
GitHub 收到 commit
    ↓
依 ci.yml 的 on: 條件觸發 Workflow「CI」
    ↓
開 3 台暫時 Runner（三個 job 並行）
    ├─ api：checkout → setup-dotnet → restore → build → test
    ├─ mvc：checkout → setup-dotnet → restore → build
    └─ web：checkout → setup-node → npm ci → test → build
    ↓
全部成功 → Actions 顯示綠色
任一失敗 → 紅色（可點 log 查錯）
```

對應檔案片段概念：

| 概念 | 在本專案的位置 |
|------|----------------|
| Workflow | `.github/workflows/ci.yml` 的 `name: CI` |
| 觸發事件 | `on.push` / `on.pull_request` |
| Job | `api` / `mvc` / `web` |
| Step | 每個 job 底下的 `steps:` |
| 不進版控的本機檔 | `.gitignore` |

---

## 6. 本機預先驗證（可選，但建議）

推上去前可先在本機跑與 CI 類似的指令：

```powershell
cd D:\01_Project\side\api
dotnet restore
dotnet build --configuration Release

cd D:\01_Project\side
dotnet test tests/HealthTracker.Api.Tests --configuration Release

cd D:\01_Project\side\mvc
dotnet restore
dotnet build --configuration Release

cd D:\01_Project\side\web
npm ci
npm test
npm run build
```

本機通過，CI 通過的機率會高很多。

---

## 7. 之後可以加什麼（尚未實作）

依優先順序建議：

1. **Branch protection**：`main` 必須 CI 通過才能 merge
2. **CD 部署**：例如 `web` 部署到 GitHub Pages（届時再用權限／Secrets；Docker 可再議）
3. **正式密鑰**：JWT `SigningKey` 改由環境變數／Secrets 注入，不要寫死在 repo
4. **更多測試**：API Service、MVC、前端畫面互動等

---

## 8. 常見問題

**Q: Actions 分頁是空的？**  
A: 確認已 push 含 `.github/workflows/ci.yml` 的 commit，且分支名是 `main` 或 `master`。

**Q: Web job 失敗在 `npm ci`？**  
A: 確認 `web/package-lock.json` 有進版控（應該要有）。

**Q: .NET job 失敗在 SDK 版本？**  
A: 對齊根目錄 `global.json`；CI 使用 `global-json-file: global.json`。

**Q: 為什麼不做部署？**  
A: 目前目標是先學會「push 後自動建置」；部署需要目標主機／平台與密鑰，可下一步再加。
