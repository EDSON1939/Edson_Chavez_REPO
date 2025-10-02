# Payments API (.NET 8 + PostgreSQL + Docker)

API para **registrar** y **consultar** pagos de servicios (agua, electricidad, telecomunicaciones).

## 🧰 Stack
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core + PostgreSQL
- Docker / Docker Compose
- Swagger (UI de pruebas)

---

## 📁 Estructura del proyecto

```
EdsonChavezRep/
├─ docker-compose.yml
├─ db/
│  └─ init/
│     └─ 01_extensions.sql              
└─ Api/
   ├─ Api/                               # Web API (Startup)
   │  ├─ Api.csproj
   │  ├─ Program.cs
   │  └─ Dockerfile                      # Dockerfile de la API
   ├─ Api_Bi/                            # Servicios/DTOs
   │  └─ Api_Bi.csproj
   └─ Core/                              # DbContext + Entidades + Migraciones
      └─ Core.csproj
```

> En `Program.cs` se ejecuta `db.Database.Migrate()` para **aplicar migraciones automáticamente** al iniciar.

---

## ⚙️ Configuración

### Cadena de conexión

- **En Docker Compose** (servicio `api`) ya se inyecta por variable de entorno:
```
ConnectionStrings__BancoDB=Host=postgres;Port=5432;Database=companymoney;Username=postgres;Password=postgres
```

- **En local (sin Docker)**:
```
Host=localhost;Port=5432;Database=companymoney;Username=postgres;Password=postgres
```

> Nota: en el Compose mapeamos Postgres a tu host en `5439:5432`.  
> - Dentro de **Docker** (API → DB): usa `Host=postgres;Port=5432`.  
> - Desde tu **PC** (psql/GUI): usa `localhost:5439`.

---

## ▶️ Ejecutar con Docker Compose

### 1) Levantar (build + up)
```bash
docker compose up -d --build
```

### 2) Ver estado
```bash
docker compose ps
# payments-db -> Up (healthy)
# payments-api -> Up
```

### 3) Accesos
- API: `http://localhost:8080`
- Swagger: `http://localhost:8080/swagger`
- Postgres (desde tu host): `localhost:5439` (user: `postgres`, pass: `postgres`, db: `companymoney`)

---

## 🗄️ Modelo de datos

Tabla `payments`:
- `payment_id` (uuid, PK, default `gen_random_uuid()`)
- `customer_id` (uuid, NOT NULL)
- `service_provider` (varchar(200), NOT NULL)
- `amount` (numeric(12,2), **> 0 y <= 1500**)
- `currency` (char(3), **'BOB'**)
- `status` (varchar(20), default **'pendiente'**)
- `created_at` (timestamptz, default **now()**)

---

## 📦 Endpoints

### 1) Registrar pago
`POST /api/banco/payments`

Body:
```json
{
  "customerId": "cfe8b150-2f84-4a1a-bdf4-923b20e34973",
  "serviceProvider": "SERVICIOS ELÉCTRICOS S.A.",
  "amount": 120.50
}
```

**Reglas:**
- Guarda en BD.
- Estado inicial: `"pendiente"`.
- Rechaza montos **> 1500**.
- Rechaza moneda distinta de **BOB** (el servicio fuerza "BOB" si viene vacío).

**Ejemplo (curl):**
```bash
curl -X POST http://localhost:8080/api/banco/payments  -H "Content-Type: application/json"  -d '{"customerId":"cfe8b150-2f84-4a1a-bdf4-923b20e34973","serviceProvider":"SERVICIOS ELÉCTRICOS S.A.","amount":120.50}'
```

**Respuesta (envelope):**
```json
{
  "status": true,
  "message": "Pago registrado.",
  "data": {
    "paymentId": "f1b0b0a1-8f7e-4af5-9f7d-4d0a4d1c1e22",
    "serviceProvider": "SERVICIOS ELÉCTRICOS S.A.",
    "amount": 120.5,
    "status": "pendiente",
    "createdAt": "2025-10-01T12:34:56Z"
  }
}
```

### 2) Consultar pagos por cliente
`GET /api/banco/payments?customerId=<GUID>`

**Ejemplo (curl):**
```bash
curl "http://localhost:8080/api/banco/payments?customerId=cfe8b150-2f84-4a1a-bdf4-923b20e34973"
```

**Respuesta:**
```json
{
  "status": true,
  "message": null,
  "data": [
    {
      "paymentId": "e2b5e6d4-7c66-4125-9a1f-3c7c0e5f0a20",
      "serviceProvider": "AGUA POTABLE S.R.L.",
      "amount": 45.3,
      "status": "pendiente",
      "createdAt": "2025-08-27T23:21:03Z"
    }
  ]
}
```

---

## 🔒 Validaciones de negocio (en el servicio)
- `amount > 0 && amount <= 1500`
- `currency == "BOB"` (si no viene, se asume `"BOB"`)
- `status` no se acepta del cliente; se fija en `"pendiente"`
- `created_at` se guarda en **UTC** (o lo pone la BD con `now()`)

---



## 📝 Notas de diseño

- **Capas**: API (controllers), Api_Bi (servicios/DTOs), Core (entidades + DbContext).
- **Envelope de respuesta** consistente:
  ```json
  { "status": true|false, "message": "texto", "data": { } | [ ] | null }
  ```
- **Swagger** habilitado para facilitar pruebas manuales.

---