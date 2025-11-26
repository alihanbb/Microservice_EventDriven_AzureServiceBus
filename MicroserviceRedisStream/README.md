# ECommerceEvents Microservices - Azure Service Bus with MassTransit

## Overview
This solution demonstrates a **Fan-Out pattern** with .NET 9, MassTransit, and Azure Service Bus. One Producer (PaymentApi) publishes events that are consumed independently by two Consumer services (Notification and Loyalty) and an Azure Function.

## Solution Structure

```
ECommerceEvents/
├── src/
│   ├── Shared/                   # Event contracts
│   ├── PaymentService/          # Producer API
│   ├── NotificationService/      # Consumer - Email notifications
│   ├── LoyaltyService/          # Consumer - Loyalty points
│   └── Function/                # Azure Function - Event Logging
└── docker-compose.yml
```

## Prerequisites

- **Azure Service Bus Namespace**: You need an Azure Service Bus namespace with a Shared Access Policy (Connection String).
- **Docker**: For running Redis and PostgreSQL.
- **.NET 9 SDK**

## Running the Solution

### 1. Start Infrastructure (Redis & Postgres)
```bash
docker-compose up -d
```

### 2. Configure Azure Service Bus
Update `appsettings.json` in `PaymentService`, `NotificationService`, `LoyaltyService` and `local.settings.json` in `Function` with your connection string:

```json
"ConnectionStrings": {
  "AzureServiceBus": "Endpoint=sb://<your-namespace>.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=..."
}
```

### 3. Run All Services

Open 4 terminals and run each service:

**Terminal 1 - PaymentService (Producer):**
```bash
cd src/PaymentService
dotnet run
```

**Terminal 2 - NotificationService:**
```bash
cd src/NotificationService
dotnet run
```

**Terminal 3 - LoyaltyService:**
```bash
cd src/LoyaltyService
dotnet run
```

**Terminal 4 - Azure Function:**
```bash
cd src/Function
dotnet run
```

### 4. Test the Fan-Out Pattern

Send a payment request:
```bash
curl -X POST http://localhost:5001/api/payment/process \
  -H "Content-Type: application/json" \
  -d '{"userId":"user123","amount":99.99}'
```

**Expected Result:**
- PaymentService publishes the event to Azure Service Bus.
- **NotificationService**, **LoyaltyService**, and **Azure Function** receive and process the SAME event independently.
- Email notification is sent (via MailKit).
- Loyalty points are calculated and logged.
- Azure Function logs the event details.

## Email Configuration

Before running NotificationService, update `appsettings.json` with your SMTP settings:

```json
{
  "EmailSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@ecommerce.com",
    "FromName": "ECommerce Platform",
    "EnableSsl": true
  }
}
```

> **Note:** For Gmail, you need to create an [App Password](https://support.google.com/accounts/answer/185833).

## Testing Validation

**Valid Request:**
```bash
curl -X POST http://localhost:5001/api/payment/process \
  -H "Content-Type: application/json" \
  -d '{"userId":"john.doe","amount":250.00}'
```

**Invalid Request (Amount = 0):**
```bash
curl -X POST http://localhost:5001/api/payment/process \
  -H "Content-Type: application/json" \
  -d '{"userId":"john.doe","amount":0}'
```

Response:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Amount": ["Amount must be greater than 0"]
  }
}
```

## Key Features

### 1. **Minimal API** (PaymentService)
- No controllers, uses endpoint routing
- Built-in FluentValidation middleware
- Clean, concise API definitions

### 2. **FluentValidation**
- Request validation before processing
- Clear validation error messages
- Automatic 400 Bad Request responses

### 3. **MailKit Email Sending**
- SMTP email delivery with HTML templates
- Professional email formatting
- Error handling and logging

### 4. **Fan-Out Pattern**
- Single event published to Azure Service Bus Topic
- Multiple independent subscriptions (Consumers)
- Guaranteed delivery to all consumers

### 5. **Azure Functions**
- Serverless event processing
- Triggered by Service Bus messages
- Independent scaling

## Troubleshooting

**Azure Service Bus Issues:**
- Verify the connection string in `appsettings.json` and `local.settings.json`.
- Ensure the queues/topics are created (MassTransit usually handles this automatically).

**Email Send Failures:**
- Verify SMTP credentials in `appsettings.json`
- Check firewall/antivirus settings
- For Gmail, ensure "Less secure app access" or App Password is configured

**Build Errors:**
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

## Technologies Used

- .NET 9
- MassTransit 8.x
- Azure Service Bus
- Azure Functions
- FluentValidation
- MailKit
- PostgreSQL (for PaymentService and LoyaltyService databases)
- Docker
