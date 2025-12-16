# StrukPaymentGateway - MVP

A simplified payment processing platform with mock payment provider for testing and demonstration purposes.

## Features

✅ **Simple one-time payment processing**  
✅ **Mock payment provider** (no real charges, perfect for testing)  
✅ **SQLite database** (single file, zero configuration)  
✅ **Webhook notifications** for payment events  
✅ **Admin panel** to view transactions and stats  
✅ **REST API** with Swagger documentation  
✅ **Test cards** for simulating different scenarios  

## Tech Stack

- **.NET 10.0** - Latest ASP.NET Core
- **Entity Framework Core** - ORM with SQLite
- **Razor Pages** - Admin panel UI
- **Bootstrap 5** - Responsive design
- **Swagger/OpenAPI** - API documentation
- **Serilog** - Structured logging

---

## Quick Start

### Prerequisites

- **.NET 10 SDK** (or .NET 8+)
- Any code editor (VS Code, Visual Studio 2022, Rider)
- Terminal/Command Prompt

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/harutk7/strukpaymentgateway.git
   cd StrukPaymentGateway
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run --project src/API/API.csproj
   ```

5. **Access the application**
   - **API**: http://localhost:7222
   - **Swagger UI**: http://localhost:7222/swagger
   - **Admin Panel**: http://localhost:7223/Admin
   - **Health Check**: http://localhost:7222/health

The SQLite database `payment_gateway.db` will be created automatically on first run.

---

## Test Cards

Use these test card numbers to simulate different payment scenarios:

| Card Number | Last 4 | Scenario | Result |
|-------------|--------|----------|--------|
| 4242424242424242 | 4242 | Success card | Always succeeds |
| 4000000000000002 | 0002 | Declined card | Card declined |
| 4000000000000019 | 0019 | Insufficient funds | Insufficient funds |
| Any card | Any | Amount >= $5000 | Amount too high (fails) |
| Any card | Any | Amount < $1000 | Always succeeds |

---

## API Endpoints

### Payments API

#### Create Payment
```http
POST /api/payments
Content-Type: application/json

{
  "customerId": "cust_123",
  "customerEmail": "customer@example.com",
  "amount": 99.99,
  "currency": "USD",
  "paymentMethodType": "CreditCard",
  "cardNumber": "4242424242424242",
  "cardExpMonth": 12,
  "cardExpYear": 2025,
  "cardCvv": "123",
  "description": "Order #1234"
}
```

**Response (200 OK):**
```json
{
  "transactionId": "abc123...",
  "status": "Succeeded",
  "amount": 99.99,
  "currency": "USD",
  "customerId": "cust_123",
  "customerEmail": "customer@example.com",
  "paymentMethodType": "CreditCard",
  "cardLast4": "4242",
  "description": "Order #1234",
  "createdAt": "2024-12-16T10:30:00Z",
  "completedAt": "2024-12-16T10:30:02Z"
}
```

#### Get Payment by ID
```http
GET /api/payments/{transactionId}
```

#### Get Payments List
```http
GET /api/payments?status=Succeeded&page=1&pageSize=25
```

**Query Parameters:**
- `status` (optional): Filter by status (Pending, Processing, Succeeded, Failed)
- `customerId` (optional): Filter by customer ID
- `page` (optional): Page number (default: 1)
- `pageSize` (optional): Items per page (default: 50, max: 100)

---

## Webhooks

StrukPaymentGateway sends webhook notifications for payment events.

### Configuration

Edit `src/API/appsettings.json`:

```json
{
  "Webhook": {
    "Enabled": true,
    "Url": "https://your-webhook-endpoint.com/webhook",
    "TimeoutSeconds": 10
  }
}
```

### Webhook Events

| Event | Description | When Sent |
|-------|-------------|-----------|
| `payment.created` | Payment initiated | When payment is created (Pending status) |
| `payment.succeeded` | Payment succeeded | When payment processing completes successfully |
| `payment.failed` | Payment failed | When payment processing fails |

### Webhook Payload

```json
{
  "event": "payment.succeeded",
  "transactionId": "abc123...",
  "timestamp": "2024-12-16T10:30:02Z",
  "data": {
    "transactionId": "abc123...",
    "status": "Succeeded",
    "amount": 99.99,
    "currency": "USD",
    "customerId": "cust_123",
    "customerEmail": "customer@example.com",
    "cardLast4": "4242",
    "createdAt": "2024-12-16T10:30:00Z",
    "completedAt": "2024-12-16T10:30:02Z"
  }
}
```

### Testing Webhooks

Use [webhook.site](https://webhook.site) to get a unique URL for testing:

1. Visit https://webhook.site
2. Copy your unique URL
3. Update `appsettings.json` with your webhook URL
4. Create a payment and watch webhook deliveries in real-time

---

## Admin Panel

Access the admin panel at: **http://localhost:7223/Admin**

### Features

- **Dashboard**: View transaction statistics and recent transactions
- **Transactions List**: Browse all transactions with filtering and pagination
- **Transaction Details**: View complete transaction information
- **Responsive Design**: Works on desktop, tablet, and mobile

---

## Project Structure

```
StrukPaymentGateway/
├── src/
│   ├── Domain/              # Domain entities and enums
│   │   ├── Entities/
│   │   │   ├── Transaction.cs
│   │   │   └── WebhookDelivery.cs
│   │   └── Enums/
│   │       ├── TransactionStatus.cs
│   │       └── PaymentMethodType.cs
│   ├── Application/         # Business logic and services
│   │   ├── DTOs/
│   │   ├── Services/
│   │   │   ├── IPaymentService.cs
│   │   │   ├── PaymentService.cs
│   │   │   ├── IWebhookService.cs
│   │   │   └── WebhookService.cs
│   │   └── MockProviders/
│   │       └── MockPaymentProvider.cs
│   └── API/                 # Web API and Admin Panel
│       ├── Controllers/
│       │   └── PaymentsController.cs
│       ├── Data/
│       │   └── PaymentDbContext.cs
│       ├── Middleware/
│       │   └── GlobalErrorHandlingMiddleware.cs
│       ├── Pages/           # Razor Pages (Admin Panel)
│       │   ├── Admin/
│       │   │   ├── Index.cshtml (Dashboard)
│       │   │   └── Transactions/
│       │   │       ├── Index.cshtml (List)
│       │   │       └── Details.cshtml (Detail)
│       │   └── Shared/
│       │       └── _Layout.cshtml
│       ├── Migrations/
│       └── Program.cs
├── logs/                    # Log files
├── payment_gateway.db       # SQLite database (auto-created)
├── README.md
└── StrukPaymentGateway.sln
```

---

## Configuration

Edit `src/API/appsettings.json` to customize:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=payment_gateway.db"
  },
  "Webhook": {
    "Enabled": true,
    "Url": "https://webhook.site/your-unique-url",
    "TimeoutSeconds": 10
  },
  "MockProvider": {
    "SimulateDelay": true,
    "MinDelayMs": 500,
    "MaxDelayMs": 1500,
    "FailureRate": 0.1
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    }
  }
}
```

---

## Logging

Logs are written to:
- **Console**: Real-time logs during development
- **File**: `logs/payment-gateway-{date}.txt`

Powered by Serilog with structured logging.

---

## Testing

### Run Automated API Tests

```bash
chmod +x tests/test-api.sh
./tests/test-api.sh
```

### Manual Testing

1. **API Testing**: Use Swagger UI at http://localhost:7222/swagger
2. **Admin Panel Testing**: Follow checklist in `tests/ADMIN_PANEL_TESTS.md`
3. **Webhook Testing**: Use webhook.site to verify webhook deliveries

---

## Database

- **Type**: SQLite
- **File**: `payment_gateway.db` (created automatically)
- **Migrations**: Applied automatically on startup

### View Database

Use any SQLite viewer:
- [DB Browser for SQLite](https://sqlitebrowser.org/) (Free GUI)
- VS Code Extension: SQLite Viewer
- Command line: `sqlite3 payment_gateway.db`

---

## Production Considerations

This is an MVP. For production use, consider:

1. **Authentication & Authorization**: Add API keys or OAuth2
2. **Real Payment Provider**: Replace MockPaymentProvider with Stripe, PayPal, etc.
3. **Database**: Migrate to PostgreSQL or SQL Server
4. **HTTPS**: Enable SSL/TLS
5. **Rate Limiting**: Add request throttling
6. **Monitoring**: Add Application Insights or similar
7. **Error Tracking**: Integrate Sentry or similar
8. **CORS**: Restrict to specific origins
9. **Validation**: Enhance card number validation
10. **Idempotency**: Add idempotency keys for payment creation

---

## License

This project is for educational and demonstration purposes.

---

## Support

For issues or questions:
- GitHub Issues: https://github.com/harutk7/strukpaymentgateway/issues
- Email: support@strukpaymentgateway.com
