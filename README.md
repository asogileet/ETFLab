# ETF Lab

依照文件需求實作的 ETF 回測系統，包含：

- 後端 (.NET 8): 回測引擎、JWT 登入、回測紀錄 API、即時報價 API
- 前端 (Vue 3 + Vite): 登入頁、策略選擇、報酬曲線圖、回測紀錄列表
- Docker: 前後端容器化
- SQL: MSSQL Schema

## 啟動方式 (本機)

### Backend

```bash
cd backend/EtfLab.Api
dotnet restore
dotnet run --urls http://localhost:5000
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

打開 http://localhost:3000

測試帳號:

- Username: admin
- Password: 1234

## Docker

```bash
cd docker
docker compose up --build
```

- Frontend: http://localhost:3000
- Backend Swagger: http://localhost:5000/swagger

## 資料庫

若要使用 MSSQL，先執行 [db/schema.sql](db/schema.sql)，再把 `backend/EtfLab.Api/appsettings.json` 的 `UseInMemoryRepository` 改為 `false`。
