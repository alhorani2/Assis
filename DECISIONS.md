# Architecture & Engineering Decisions

## 1. Key Design Decisions

### Backend (.NET 10 Web API)
- **Backend-for-Frontend (BFF) Proxy for NHTSA vPIC:** Instead of calling the public NHTSA vPIC API directly from the browser, the .NET backend proxies, validates, trims, sorts, and deduplicates the upstream responses (`AllMakes`, `GetVehicleTypes`, `GetModels`).
- **Typed `HttpClient` + `IMemoryCache`:** `VehiclesService` uses a typed `HttpClient` configured with `BaseAddress`, a 15-second timeout, and `Accept: application/json`. Vehicle types per make are cached in-memory for 30 minutes to reduce repeated upstream calls.
- **Global Exception Handling Middleware:** `ExceptionHandlingMiddleware` centralizes error handling (`ArgumentOutOfRangeException` -> `400`, `HttpRequestException` -> `502`, unhandled `Exception` -> `500`) and returns `ProblemDetails` JSON, keeping `VehiclesController` free of repetitive `try/catch` blocks.

### Frontend (Angular 17 Standalone)
- **Simple, Maintainable Structure:** Organized into `models/vehicle.model.ts`, `services/vehicle.service.ts`, and `app.component.ts` using standard `HttpClient`, `FormsModule`, and `*ngIf`/`*ngFor` without heavy state-management libraries.
- **Make Autocomplete + Single Results Table:** On `ngOnInit()`, the app fetches `AllMakes` (`limit=50`), auto-selects the first make to load its vehicle types, and uses a debounced (300 ms) autocomplete input so users can search any make. A single table switches between **All Makes** and **Models**.
- **Relative `/api/Vehicles` Base Path:** Uses `proxy.conf.json` during `ng serve` and an Nginx reverse proxy (`nginx.conf`) in Docker/production so no environment-specific URLs are hardcoded in the Angular bundle.

### Containerization & Hosting
- **Multi-Stage Dockerfiles:** Both `BackEnd/Dockerfile` (`.NET 10 SDK` -> `aspnet:10.0`) and `Front end/frontEnd/Dockerfile` (`node:20-alpine` -> `nginx:alpine`) use multi-stage builds to keep final images small.
- **AWS Free Tier (EC2 + Docker Compose):** A single `t2.micro` or `t3.micro` Ubuntu EC2 instance running Docker Compose exposes Nginx on port `80` and keeps the .NET backend internal on the Docker network (or optionally mapped for debugging).

---

## 2. Assumptions Made
- The NHTSA vPIC API (`https://vpic.nhtsa.dot.gov/api/vehicles/`) is publicly reachable from the host/container without an API key.
- `AllMakes` is limited to `50` items per query by default to keep initial load and autocomplete fast; users narrow results via the `search` query parameter.
- A single-instance deployment is sufficient for current traffic, so `IMemoryCache` does not need distributed synchronization.
- Local development runs the backend on `http://localhost:5203` (or via Docker Compose on port `80`).

---

## 3. Trade-Offs & Next Steps
- **In-Memory Cache vs. Redis:** `IMemoryCache` is zero-cost and simple, but cache entries are lost on container restart and not shared across multiple instances. *Next step:* Move to Redis (`IDistributedCache`) if scaling horizontally, and cache `getallmakes` as well.
- **EC2 + Docker Compose vs. ECS/App Runner:** EC2 Free Tier avoids managed-service costs and keeps deployment straightforward, at the cost of manual OS/security patching and no auto-scaling. *Next step:* Add a CI/CD pipeline (GitHub Actions) to build/push images and deploy automatically, plus HTTPS via Let's Encrypt (Certbot) or an ALB/Cloudflare.
- **Testing:** Currently verified via compilation/builds (`dotnet build`, `ng build`). *Next step:* Add unit tests for `VehiclesService` (mocked `HttpMessageHandler`) and `AppComponent`.

---

## 4. How AI Was Used (and One Mistake Fixed)
- **How AI Helped:** AI was used to scaffold the Angular `VehicleService`, `AppComponent` autocomplete + single-table UI, CSS styling, `ExceptionHandlingMiddleware`, Dockerfiles, and this documentation.
- **One Thing AI Got Wrong That Was Fixed:**
  In `BackEnd/BackEnd/Program.cs`, `builder.Services.AddHttpClient<IVehicleService, VehiclesService>(...)` was followed later by `builder.Services.AddScoped<IVehicleService, VehiclesService>();`. The second registration overwrote the typed `HttpClient` registration, causing DI to inject an unconfigured `HttpClient` (`BaseAddress == null`) into `VehiclesService` and throwing:
  `System.InvalidOperationException: An invalid request URI was provided. Either the request URI must be an absolute URI or BaseAddress must be set.`
  Removing the duplicate `AddScoped<IVehicleService, VehiclesService>()` registration resolved the issue.
