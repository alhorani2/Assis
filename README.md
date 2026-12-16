# Vehicle Lookup App

A full-stack vehicle lookup application powered by a **.NET 10 Web API** backend (proxying the public NHTSA vPIC API) and an **Angular 17** frontend.

## Project Structure

- `BackEnd/` — .NET 10 Web API (`VehiclesController`, `VehiclesService`, `ExceptionHandlingMiddleware`, `Dockerfile`)
- `Front end/frontEnd/` — Angular 17 standalone app (`VehicleService`, `AppComponent`, `Dockerfile`, `nginx.conf`)
- `docker-compose.yml` — Multi-container setup (`backend` + `frontend` via Nginx reverse proxy)
- `DECISIONS.md` — Architecture decisions, assumptions, trade-offs, next steps, and AI usage notes

---

## Step-by-Step Instructions to Run Locally

### Prerequisites
- **.NET 10 SDK** (`dotnet --version`)
- **Node.js 20+** and **npm** (`node -v`, `npm -v`)
- *(Optional)* **Docker Desktop** if running with Docker Compose

---

### Option A: Run Locally Without Docker

#### Step 1: Start the Backend API
1. Open a terminal in the backend project folder:
   ```powershell
   cd BackEnd/BackEnd
   ```
2. Restore dependencies and run the API:
   ```powershell
   dotnet restore
   dotnet run
   ```
3. Confirm it is listening on **`http://localhost:5203`** (keep this terminal open).
   - You can test it directly in your browser or terminal:
     `http://localhost:5203/api/Vehicles/AllMakes?limit=5`

#### Step 2: Start the Angular Frontend
1. Open a **second** terminal in the frontend folder:
   ```powershell
   cd "Front end/frontEnd"
   ```
2. Install npm packages (first time only):
   ```powershell
   npm install
   ```
3. Start the Angular dev server and open the browser automatically:
   ```powershell
   ng serve --o
   ```
   *(If `ng` is not installed globally, use `npx ng serve --o` or `npm start` and open **`http://localhost:4200`**.)*
   - `src/proxy.conf.json` automatically forwards `/api/*` requests to `http://localhost:5203`.
   - On page load, the app calls `/api/Vehicles/AllMakes?limit=50`, populates the **All Makes** table, and loads **Vehicle Types** for the first make.

---

### Option B: Run Locally With Docker Compose

1. Make sure **Docker Desktop** is running.
2. From the root project folder (where `docker-compose.yml` is located):
   ```bash
   docker compose up --build
   ```
   *(Note: If your frontend folder is `frontEnd` instead of `Front end/frontEnd`, update the `frontend.build.context` path in `docker-compose.yml` first.)*
3. Open **`http://localhost`** in your browser.
4. To stop the containers:
   ```bash
   docker compose down
   ```

---

## API Endpoints

| Method | Endpoint | Query Params | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Vehicles/AllMakes` | `search` (optional), `limit` (optional, 1–15000) | Returns vehicle makes |
| `GET` | `/api/Vehicles/GetVehicleTypes` | `makeId` (required) | Returns vehicle types for a make (cached 30 min) |
| `GET` | `/api/Vehicles/GetModels` | `makeId` (required), `year` (required), `vehicleType` (optional) | Returns vehicle models |

---

## Deploy & Update on AWS EC2 (Free Tier)

### Initial Setup
1. Launch an **Ubuntu Server 24.04 LTS** (`t2.micro` or `t3.micro`) EC2 instance with Security Group rules allowing **SSH (22)** from **My IP** and **HTTP (80)** from `0.0.0.0/0`.
2. SSH into the instance, install Docker, and add a 2 GB swap file:
   ```bash
   sudo apt update && sudo apt install -y docker.io docker-compose-v2 git
   sudo usermod -aG docker $USER
   newgrp docker

   sudo fallocate -l 2G /swapfile
   sudo chmod 600 /swapfile
   sudo mkswap /swapfile
   sudo swapon /swapfile
   ```
3. Clone/upload the project into `~/app` and build one service at a time:
   ```bash
   cd ~/app
   docker compose build backend
   docker compose build frontend
   docker compose up -d
   ```

### Updating After Code Changes
```bash
cd ~/app
git pull # or upload updated files via scp
docker compose build backend   # if backend changed
docker compose build frontend  # if frontend changed
docker compose up -d
```

### Security Notes
- **Never commit credentials**, `.pem` SSH keys, `.env` files, or AWS access keys to Git.
- Use **IAM Roles** attached to the EC2 instance if accessing other AWS services.
