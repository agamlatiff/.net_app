# 🛒 Mini E-Commerce: Tech Stack & Sprint Plan

Project latihan full-stack .NET dengan pendekatan **Opsi B**: aplikasi .NET dijalankan lokal, sedangkan PostgreSQL + Redis berjalan di Docker.

---

## 1. Arsitektur

```mermaid
flowchart LR
    U["Browser"] --> C["Blazor WebAssembly<br/>App.Client"]
    C -- "HTTP/JSON + JWT" --> A["ASP.NET Core Web API<br/>App.Api"]
    C <-- "SignalR (realtime)" --> A
    A -- "Dapper + Npgsql (Raw SQL)" --> P[("PostgreSQL<br/>Docker :5432")]
    A -- "StackExchange.Redis" --> R[("Redis<br/>Docker :6379")]
```

### Peran Redis di project ini
| Kegunaan | Struktur data Redis | Contoh key |
|---|---|---|
| Cache katalog | String (JSON) + TTL | `product:{id}`, `categories:all` |
| Refresh token | String + TTL | `refresh:{token}` → `userId` |
| Keranjang belanja | Hash + TTL | `cart:{userId}` → `{productId: qty}` |
| Rate limiting | Counter (`INCR` + `EXPIRE`) | `ratelimit:{userId}:{menit}` |
| Produk terlaris | Sorted Set | `products:bestseller` |
| Distributed lock checkout | String (`SET NX PX`) | `lock:product:{id}` |
| Notifikasi | Pub/Sub / SignalR backplane | channel `notifications` |

---

## 2. Tech Stack

| Layer | Teknologi |
|---|---|
| Runtime | **.NET 10 (LTS)** |
| Backend | **ASP.NET Core Web API** (Controllers) |
| Data Access | **Dapper** + `Npgsql` (Raw SQL) |
| Database | **PostgreSQL 17** (`postgres:17-alpine`) |
| Cache & data cepat | **Redis 8** (`redis:8-alpine`) + `StackExchange.Redis` + `Microsoft.Extensions.Caching.StackExchangeRedis` |
| Auth | `Microsoft.AspNetCore.Authentication.JwtBearer`, `PasswordHasher<T>`, Role-based authorization |
| Realtime | **SignalR** (+ `Microsoft.AspNetCore.SignalR.StackExchangeRedis` sebagai backplane) |
| API Docs | `Microsoft.AspNetCore.OpenApi` + **Scalar** |
| Validasi | **DataAnnotations** (bawaan .NET) |
| Frontend | **Blazor WebAssembly (Standalone)** + Bootstrap 5, `AuthenticationStateProvider`, `Microsoft.AspNetCore.SignalR.Client` |
| Shared | Class Library `App.Shared` (DTO) |
| Testing | xUnit |
| Container | Docker Desktop + Docker Compose |
| Tools | pgAdmin / DBeaver, Redis Insight, Git, VS Code / Visual Studio / Rider |

### Struktur Folder
```
test-coding/
├── docker-compose.yml
├── MiniEcommerce.slnx
├── src/
│   ├── App.Api/        # Controllers, Data, Entities, Repositories, Services, Hubs, Middleware
│   ├── App.Client/     # Pages, Components, Services, Auth
│   └── App.Shared/     # DTOs
└── tests/
    └── App.Api.Tests/
```

---

## 3. Domain Model

```mermaid
erDiagram
    USER ||--o{ ORDER : places
    CATEGORY ||--o{ PRODUCT : contains
    ORDER ||--|{ ORDER_ITEM : has
    PRODUCT ||--o{ ORDER_ITEM : "ordered in"
    PRODUCT ||--o{ STOCK_MOVEMENT : tracks
    USER { int Id string Email string PasswordHash string FullName string Role }
    CATEGORY { int Id string Name string Description }
    PRODUCT { int Id string Name decimal Price int Stock int CategoryId uint xmin }
    ORDER { int Id string OrderNumber int UserId string Status decimal TotalAmount datetime CreatedAt }
    ORDER_ITEM { int Id int OrderId int ProductId string ProductName decimal UnitPrice int Quantity }
    STOCK_MOVEMENT { int Id int ProductId int QuantityChange string Type string Reference datetime CreatedAt }
```

> [!NOTE]
> `xmin` adalah kolom sistem Postgres yang dipakai sebagai **concurrency token** (optimistic locking) lewat query `WHERE xmin = @Xmin`. `OrderItem` menyimpan `ProductName` dan `UnitPrice` supaya riwayat order tidak berubah ketika harga produk diubah.

---

## 4. Daftar Endpoint API

| Area | Method & Route | Akses |
|---|---|---|
| Auth | `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout` | Publik / Login |
| Kategori | `GET /api/categories` | Publik |
| | `POST/PUT/DELETE /api/categories/{id}` | Admin |
| Produk | `GET /api/products?page&pageSize&categoryId&search`, `GET /api/products/{id}` | Publik |
| | `POST/PUT/DELETE /api/products/{id}` | Admin |
| | `GET /api/products/bestsellers` | Publik |
| Keranjang | `GET /api/cart`, `POST /api/cart/items`, `PUT /api/cart/items/{productId}`, `DELETE /api/cart/items/{productId}`, `DELETE /api/cart` | Customer |
| Order | `POST /api/orders/checkout`, `GET /api/orders/my`, `GET /api/orders/{id}` | Customer |
| | `GET /api/orders`, `PUT /api/orders/{id}/status` | Admin |
| Realtime | Hub `/hubs/notifications` | Login |

---

## 5. Sprint Plan (Inti)

> [!NOTE]
> Pola setiap sprint: **penjelasan konsep → minta izin → implementasi → kamu coba sendiri → review**. Satu sprint = satu sesi belajar.

### Sprint 0: Persiapan Lingkungan
- Install .NET 10 SDK, Docker Desktop, Git, dan editor
- Setup Git: `git config user.name/user.email`, `git init`, buat repo di GitHub, lalu hubungkan remote (lihat bagian **Git Workflow**)
- **Selesai jika:** `dotnet --list-sdks` menampilkan 10.x, `docker compose version` berhasil, dan commit pertama (`PROJECT_PLAN.md`) sudah ter-push ke GitHub

### Sprint 1: Struktur Solution
- Buat solution + project Api, Client, Shared, Tests, lalu atur project reference dan `.gitignore`
- **Konsep:** solution vs project, `Program.cs`, `launchSettings.json`
- **Selesai jika:** `dotnet build` sukses, dan template API serta Blazor bisa dijalankan

### Sprint 2: Infrastruktur Docker
- `docker-compose.yml` untuk Postgres + Redis (port, volume, env, healthcheck)
- **Konsep:** image vs container, port mapping, volume
- **Selesai jika:** bisa konek ke Postgres via pgAdmin, dan Redis membalas `PING` dengan `PONG`

### Sprint 3: PostgreSQL + Dapper (Raw SQL)
- Semua entity (`Entities/`), skema SQL manual (`001_init.sql` & `002_seed.sql`), `DbConnectionFactory` (`Npgsql`), `DefaultTypeMap.MatchNamesWithUnderscores = true`, User Secrets untuk connection string, dan endpoint tes `/api/health/db`
- **Konsep:** Npgsql, Dapper, Raw SQL schema, snake_case ↔ PascalCase mapping, User Secrets, Dependency Injection
- **Selesai jika:** 6 tabel & seed data terbentuk di Postgres, dan `GET /api/health/db` mengembalikan status `healthy`

### Sprint 4: API Katalog (CRUD)
- CRUD Kategori & Produk, DTO (`App.Shared`), **Repository + Interface**, Service layer, DataAnnotations, pagination + filter + search sederhana
- **Konsep:** REST, DTO vs Entity, async/await, status code, Scalar
- **Selesai jika:** semua endpoint katalog lolos dicoba di Scalar

### Sprint 5: Autentikasi JWT + Role
- Register/login dengan hashing password, generate access token (JWT), refresh token disimpan di **Redis**, logout = hapus token
- `[Authorize(Roles = "Admin")]` di endpoint tulis katalog
- **Konsep:** autentikasi vs otorisasi, claims, JWT, token rotation
- **Selesai jika:** Customer ditolak (403) saat menambah produk, sedangkan Admin berhasil

### Sprint 6: Redis Caching Katalog
- Cache-aside untuk detail produk dan daftar kategori, TTL, invalidasi cache saat data berubah, logging hit/miss
- **Konsep:** cache-aside, TTL, cache invalidation
- **Selesai jika:** request kedua tercatat *cache hit*, dan key terlihat di Redis Insight

### Sprint 7: Blazor Dasar + Login
- CORS, `HttpClient` + handler yang otomatis melampirkan JWT, `AuthenticationStateProvider` custom
- Halaman: Login/Register, Katalog (search, filter, pagination), Detail Produk, Admin: kelola Produk & Kategori
- **Konsep:** komponen Razor, lifecycle, `EditForm`, routing, `AuthorizeView`
- **Selesai jika:** user bisa login, dan menu Admin hanya muncul untuk Admin

### Sprint 8: Keranjang Belanja (Redis)
- API keranjang dengan Redis Hash + TTL 7 hari, validasi stok saat menambah item
- UI: tombol "Tambah ke Keranjang", halaman keranjang, badge jumlah item di navbar
- **Konsep:** Redis Hash, kenapa keranjang cocok disimpan di Redis
- **Selesai jika:** isi keranjang tetap ada setelah refresh, dan hilang otomatis setelah TTL habis

### Sprint 9: Checkout & Order (Transaction + Concurrency)
- Checkout: baca keranjang → mulai **transaction** → cek & kurangi stok → buat Order + OrderItem → catat StockMovement → commit → kosongkan keranjang
- Cegah stok minus: **optimistic locking** (`xmin`) + retry, lalu bandingkan dengan **distributed lock Redis**
- Simulasi 2 user checkout bersamaan untuk produk dengan stok terakhir
- UI: halaman checkout, riwayat order (Customer), kelola status order (Admin)
- **Konsep:** ACID, transaction, race condition, optimistic vs pessimistic lock
- **Selesai jika:** dari 2 checkout bersamaan untuk stok 1, hanya 1 yang berhasil

### Sprint 10: Redis Lanjutan (Rate Limiting + Terlaris)
- Middleware rate limiting berbasis Redis (`INCR` + `EXPIRE`), response `429 Too Many Requests`
- Produk terlaris: `ZINCRBY` saat checkout, `ZREVRANGE` untuk Top 10, ditampilkan di halaman utama
- **Konsep:** fixed-window rate limiting, Sorted Set
- **Selesai jika:** request ke-101 dalam satu menit ditolak, dan daftar terlaris otomatis ter-update

### Sprint 11: Notifikasi Realtime (SignalR)
- `NotificationHub`, Redis backplane, kirim notifikasi: order baru (ke Admin), status order berubah (ke Customer), stok menipis (ke Admin)
- UI: toast notifikasi dan update stok langsung tanpa refresh
- **Konsep:** WebSocket, SignalR groups, backplane untuk scale-out
- **Selesai jika:** Admin langsung menerima notifikasi saat Customer checkout di tab lain

### Sprint 12: Polishing
- Global error handling (ProblemDetails), structured logging, konfigurasi per environment, unit test untuk service (Checkout, Cart) dengan mock Repository
- **Selesai jika:** error tampil rapi di UI, dan semua test lolos

---

## 6. Sprint Bonus (Opsional)

| # | Fitur | Konsep |
|---|---|---|
| B1 | Full-text search produk | `tsvector`, index GIN |
| B2 | Atribut produk fleksibel (warna, ukuran) | Kolom JSONB |
| B3 | Dashboard laporan penjualan Admin | Agregasi, GROUP BY, view, chart di Blazor |
| B4 | Upload gambar produk | `IFormFile`, static files |
| B5 | Email konfirmasi order & laporan harian | `BackgroundService` / Hangfire |
| B6 | Soft delete + audit log | Kolom `deleted_at`, filter SQL, audit table |
| B7 | Full Docker (Opsi C) | Dockerfile multi-stage, nginx untuk Blazor |
| B8 | CI build + test otomatis setiap Pull Request | GitHub Actions, status check di branch protection |

---

## 7. Git Workflow

Strategi yang dipakai: **GitHub Flow + Conventional Commits**. Strategi ini sederhana dan cocok untuk solo project, tapi kebiasaannya sama dengan yang dipakai di tim.

### 7.1 Branching

```mermaid
flowchart LR
    M1["main"] --> F1["feature/sprint-01-solution-structure"]
    F1 -- "Pull Request + merge" --> M2["main (tag v0.1.0)"]
    M2 --> F2["feature/sprint-02-docker-infra"]
    F2 -- "Pull Request + merge" --> M3["main (tag v0.2.0)"]
```

| Branch | Fungsi | Aturan |
|---|---|---|
| `main` | Kode stabil, selalu bisa di-build & dijalankan | Tidak boleh commit langsung, hanya lewat Pull Request |
| `feature/sprint-XX-nama` | Pekerjaan satu sprint / fitur | Dibuat dari `main`, dihapus setelah merge |
| `fix/nama-bug` | Perbaikan bug | Dibuat dari `main` |
| `docs/nama` | Perubahan dokumentasi saja | Dibuat dari `main` |

Contoh nama branch: `feature/sprint-05-jwt-auth`, `fix/cart-ttl-not-reset`, `docs/update-progress`.

### 7.2 Conventional Commits

Format: `<type>(<scope>): <deskripsi singkat>`

| Type | Kapan dipakai | Contoh |
|---|---|---|
| `feat` | Fitur baru | `feat(cart): add item to redis cart` |
| `fix` | Perbaikan bug | `fix(checkout): prevent negative stock` |
| `refactor` | Ubah struktur kode tanpa ubah perilaku | `refactor(api): extract product service` |
| `test` | Menambah/ubah test | `test(checkout): add concurrency test` |
| `docs` | Dokumentasi | `docs: update sprint progress` |
| `chore` | Konfigurasi, dependency, tooling | `chore: add docker-compose for postgres and redis` |
| `style` | Format kode | `style: apply dotnet format` |

**Scope** yang dipakai: `api`, `client`, `shared`, `db`, `auth`, `catalog`, `cart`, `order`, `cache`, `realtime`, `docker`.

Tips: commit kecil dan sering. Satu commit = satu perubahan logis.

### 7.3 Alur Kerja Setiap Sprint

```powershell
# 1. Mulai dari main terbaru
git switch main
git pull

# 2. Buat branch sprint
git switch -c feature/sprint-03-dapper-postgres

# 3. Kerjakan, lalu commit bertahap
git add .
git commit -m "feat(db): add entities and initial sql schema"
git commit -m "feat(db): add dapper connection factory and health check"

# 4. Push branch & buat Pull Request di GitHub
git push -u origin feature/sprint-03-dapper-postgres

# 5. Review PR sendiri (cek diff), lalu Squash & Merge ke main

# 6. Update lokal, beri tag, dan hapus branch
git switch main
git pull
git tag -a v0.3.0 -m "Sprint 3: PostgreSQL + Dapper"
git push origin v0.3.0
git branch -d feature/sprint-03-dapper-postgres
```

### 7.4 Checklist Pull Request

- [ ] `dotnet build` sukses tanpa warning baru
- [ ] `dotnet test` lolos (mulai Sprint 12, atau lebih awal jika test sudah ada)
- [ ] Aplikasi sudah dicoba jalan secara manual
- [ ] Tidak ada secret/password di dalam commit
- [ ] Migration baru (jika ada) sudah dicek
- [ ] `PROJECT_PLAN.md` progress tracker diperbarui

### 7.5 Aturan Keamanan Repo

> [!WARNING]
> Jangan pernah commit password, JWT secret key, atau connection string production.

- Simpan secret saat development dengan **User Secrets**: `dotnet user-secrets set "Jwt:Key" "..."`
- `appsettings.Development.json` hanya berisi nilai lokal yang aman (misal password Postgres lokal di Docker)
- Kredensial Docker Compose diletakkan di file `.env` (masuk `.gitignore`), dengan contoh di `.env.example`
- `.gitignore` dibuat dari `dotnet new gitignore` (mengabaikan `bin/`, `obj/`, `.vs/`, dll.)

### 7.6 Versioning & Release

- Tag setiap akhir sprint memakai **Semantic Versioning**: `v0.1.0` (Sprint 1) … `v0.12.0` (Sprint 12), lalu `v1.0.0` setelah semua sprint inti selesai.
- Opsional: buat **GitHub Release** dari tag berisi ringkasan sprint.

### 7.7 Proteksi Branch (GitHub)

Settings → Branches → Add rule untuk `main`:
- Require a pull request before merging
- Require status checks to pass (aktif setelah Sprint Bonus B8 / GitHub Actions dibuat)

---

## 8. Progress Tracker

| Sprint | Status |
|---|---|
| 0. Persiapan Lingkungan | ✅ Selesai |
| 1. Struktur Solution | ✅ Selesai |
| 2. Infrastruktur Docker | ✅ Selesai |
| 3. PostgreSQL + Dapper (Raw SQL) | ✅ Selesai |
| 4. API Katalog | ⏳ Sedang dikerjakan |
| 5. Auth JWT + Role | ⬜ |
| 6. Redis Caching | ⬜ |
| 7. Blazor Dasar + Login | ⬜ |
| 8. Keranjang (Redis) | ⬜ |
| 9. Checkout & Order | ⬜ |
| 10. Rate Limiting + Terlaris | ⬜ |
| 11. Notifikasi Realtime | ⬜ |
| 12. Polishing | ⬜ |
| Bonus B1–B8 | ⬜ |
