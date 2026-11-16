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

## 7. Branch protection（保護主線）

Branch protection **不是寫在程式碼裡**，而是在 GitHub 網頁設定：規定 `main` 要怎麼才能改動。  
目的：就算有人（含你自己）想把壞掉的程式合進去，**CI 沒過就不能 merge**。

本專案 repo：https://github.com/yeats1991/my-health-tracker

### 7.1 它解決什麼問題？

| 沒有保護 | 有保護 |
|----------|--------|
| 可直接 `push` 到 `main`，壞掉的 commit 也能上去 | 可要求：不能直接 push，只能走 PR |
| PR 就算 CI 紅了也能硬 merge | 可要求：CI（status check）必須全綠才能 merge |

和 CI 的關係：

```text
開 PR → Actions 跑 CI（build + test）
         ↓
     全綠 → 允許 Merge
     有紅 → Merge 按鈕鎖住（若有勾 Require status checks）
```

### 7.2 建議設定步驟（網頁）

1. 打開：  
   https://github.com/yeats1991/my-health-tracker/settings/branches  
   （路徑：Repo → **Settings** → **Branches**）
2. 點 **Add branch protection rule**（或 Add classic branch protection rule）
3. **Branch name pattern** 填：`main`
4. 勾選建議項目：

| 選項 | 建議 | 意思 |
|------|------|------|
| **Require a pull request before merging** | 建議勾 | 不能直接改 `main`，要先開 PR |
| └ Require approvals | 一人練習可先不勾 | 要別人審查才能合；單人可略過 |
| **Require status checks to pass before merging** | **一定要勾** | CI 沒過不能 merge |
| └ Require branches to be up to date before merging | 可勾 | merge 前要先跟上最新 `main` |
| Status checks 搜尋並勾選 | 勾你的 CI | 見下方 7.3 |
| **Do not allow bypassing the above settings** | 可勾 | 管理員也不能繞過（較嚴） |

5. 存檔：**Create** / **Save changes**

> 若介面是較新的 **Rulesets**：Create ruleset → Target `main` → 同樣勾 Require a pull request、Require status checks，效果相同。

### 7.3 要勾哪個 Status check？

勾選 **Require status checks to pass before merging** 後，下方會出現搜尋框。

本專案 CI job 的**正確名稱**（與 `.github/workflows/ci.yml` 的 `name:` 一致）是：

```text
Build & Test API
Build MVC
Build & Test Web
```

**建議三個都加。**

### 7.3.1 搜尋框是空的？（常見）

Actions 已全綠，但 status checks 下拉是空的——很常見。處理方式：

1. **手動打字加入（優先試這個）**  
   在搜尋框**逐字輸入**上面的名稱（例如先打 `Build MVC`），選到或按 Enter 加進去；三個都加完再 Save。  
   下拉沒列出不等於不能加，很多時候要自己輸入。

2. **確認你在對的設定頁**  
   - Classic：Settings → **Branches** → Branch protection rule  
   - 新版：Settings → **Rules** → Rulesets → Require status checks to pass  
   兩種都可以；Rulesets 同樣常要**手動輸入** check 名稱。

3. **用 PR 讓 GitHub「認識」這些 check**  
   有時只有 push 到 `main` 時，設定頁列表仍空白；開一條 PR 跑過 CI 後較容易出現：

   ```powershell
   cd D:\01_Project\side
   git checkout -b chore/seed-status-checks
   git commit --allow-empty -m "chore: seed status checks for branch protection"
   git push -u origin chore/seed-status-checks
   ```

   到 GitHub 開 PR → `main`，等 Actions 全綠後，回到 Branch protection，再搜尋／輸入上述三個名稱。

4. **到 PR 頁核對實際 check 名稱**  
   打開任一 PR → 下方 Checks／Conversation 裡會顯示精確名稱，**以那裡顯示的文字為準**（必須一字不差）。

5. **先存「只要 PR」也行**  
   若暫時加不進 status check：可先只勾 **Require a pull request before merging** 並 Save；等 PR 跑過、名稱出現後，再編輯 rule 把三個 check 補上。

### 7.4 完整練習：開分支 → push → 開 PR → 等 CI 綠 → Merge

有 Branch protection 之後，**不要再直接改 `main`**。日常流程如下。

#### 觀念圖

```text
main（受保護）
  │
  ├─ 你開分支 feature/xxx（在本機）
  │     改程式 → commit → push 分支
  │
  └─ GitHub 開 Pull Request（分支 → main）
        → Actions 跑 CI
        → 全綠才能 Merge
        → Merge 後 main 更新，功能分支可刪
```

Repo：https://github.com/yeats1991/my-health-tracker

---

#### Step 1：確認在最新的 main

```powershell
cd D:\01_Project\side
git checkout main
git pull origin main
```

#### Step 2：開新分支

分支名建議有意義，例如 `feature/...`、`fix/...`、`docs/...`：

```powershell
git checkout -b docs/update-ci-guide
```

`-b` = 建立並切換到新分支。之後所有修改都在這條分支上。

#### Step 3：改東西並 commit

例如先只改說明文件，或任意小改：

```powershell
git status
git add .
git commit -m "docs: clarify branch and PR workflow"
```

（若沒有變更，可暫時改 `docs/CI設定與操作說明.md` 加一行再 commit。）

#### Step 4：把分支 push 到 GitHub

第一次推這個分支：

```powershell
git push -u origin docs/update-ci-guide
```

`-u` 之後同一分支只要 `git push` 即可。  
此時 **還不會**改到 `main`；GitHub 上只是多了一條遠端分支。

#### Step 5：開 Pull Request（PR）

任選一種方式：

**A. 網頁（最直覺）**

1. 打開 https://github.com/yeats1991/my-health-tracker  
2. push 後通常會出現黃色橫幅 **Compare & pull request** → 點它  
3. 或點 **Pull requests** → **New pull request**  
4. 確認：  
   - base：`main`（要合進去的目標）  
   - compare：`docs/update-ci-guide`（你的分支）  
5. 填 Title（可沿用 commit 訊息）→ **Create pull request**

**B. 瀏覽器捷徑**

push 成功後終端機常會印類似連結，或開：

```text
https://github.com/yeats1991/my-health-tracker/compare/main...docs/update-ci-guide
```

#### Step 6：等 CI 全綠

1. PR 頁面往下看 **Checks**／Conversation 裡的狀態  
2. 或點 repo 的 **Actions** 看這次 run  
3. 等到三個都過：  
   - Build & Test API  
   - Build MVC  
   - Build & Test Web  
4. 全綠後，Branch protection 才會允許 Merge  

若變紅：點失敗 job 看 log → 本機修好 → 同一分支再 `git add` / `commit` / `git push`，PR 會自動更新並重跑 CI（**不必重開 PR**）。

#### Step 7：Merge

1. 回到 PR 頁  
2. 確認 Merge 按鈕可按（不再灰、不再寫 required checks failed）  
3. 點 **Merge pull request** → **Confirm merge**  
4. 可選 **Delete branch**（刪遠端功能分支，保持乾淨）

#### Step 8：本機回到 main 並同步

```powershell
git checkout main
git pull origin main
```

可選：刪本機已合併的分支

```powershell
git branch -d docs/update-ci-guide
```

---

#### 對照：每一步在做什麼？

| 步驟 | 在哪裡 | 作用 |
|------|--------|------|
| 開分支 | 本機 | 與 `main` 隔離，大膽改 |
| push 分支 | → GitHub | 備份／讓 PR 看得到，尚未進主線 |
| 開 PR | GitHub | 提出「請把這些改動合進 main」 |
| CI | GitHub Actions | 自動 build + test 當守門員 |
| Merge | GitHub | 通過後才寫入 `main` |

#### 想驗證保護有生效

故意讓測試失敗再開 PR（例如暫時改錯一個 `expect`），應會看到不能 Merge；改回來 push 後變綠才能合。

### 7.5 注意事項

- **Private repo + 免費帳號**：Branch protection 一般可用；少數進階規則（例如部分 Rulesets 功能）可能受方案限制，經典 Branch protection rule 通常夠用。
- 若你勾了「Require a pull request」，之後對 `main` 直接 `git push` 會被拒絕——這是正常的。
- 緊急要改設定：Settings → Branches → 編輯或刪除該 rule。

### 7.6 和本專案學習路徑的關係

```text
✅ CI 建置
✅ CI + 測試
→ 你在這裡：Branch protection（網頁設定，無程式碼）
⏭ 下一步：CD（例如 web → GitHub Pages）
```

---

## 8. 之後可以加什麼（尚未實作）

依優先順序建議：

1. **CD 部署**：例如 `web` 部署到 GitHub Pages（届時再用權限／Secrets；Docker 可再議）
2. **正式密鑰**：JWT `SigningKey` 改由環境變數／Secrets 注入，不要寫死在 repo
3. **更多測試**：API Service、MVC、前端畫面互動等

---

## 9. 常見問題

**Q: Actions 分頁是空的？**  
A: 確認已 push 含 `.github/workflows/ci.yml` 的 commit，且分支名是 `main` 或 `master`。

**Q: Web job 失敗在 `npm ci`？**  
A: 確認 `web/package-lock.json` 有進版控（應該要有）。

**Q: .NET job 失敗在 SDK 版本？**  
A: 對齊根目錄 `global.json`；CI 使用 `global-json-file: global.json`。

**Q: 為什麼不做部署？**  
A: 目前目標是先學會「push 後自動建置」；部署需要目標主機／平台與密鑰，可下一步再加。
