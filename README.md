# 🤖 Aegis Telegram Car Insurance Bot

A .NET 8 Telegram bot for automated car insurance sales with AI-powered document processing and policy generation.

## 📁 Project Structure

```
aegis-telegram-bot/
├── src/
│   ├── Domain/                    # Domain entities and interfaces
│   │   ├── Models/               # Business entities (User, Policy, Passport, VRC, etc.)
│   │   ├── IRepositories/        # Repository interfaces
│   │   └── Options/              # Configuration options
│   ├── Application/              # Business logic layer
│   │   ├── CQRS/                # Commands and Queries
│   │   │   ├── Commands/        # Write operations
│   │   │   └── Queries/         # Read operations
│   │   ├── Services/            # Business services
│   │   └── Formatting/          # Data formatting utilities
│   ├── Infrastructure/           # External services and data access
│   │   ├── Databases/           # Database connections
│   │   ├── External/            # Third-party services (OpenAI, Mindee)
│   │   ├── Repositories/        # Data access implementations
│   │   └── Services/            # Infrastructure services
│   └── Bot/                     # Telegram bot interface
│       ├── Program.cs           # Application entry point
│       ├── TelegramBot.cs       # Bot implementation
│       └── appsettings.json     # Configuration
├── tests/                       # Unit tests
├── docker-compose.yml           # Docker orchestration
├── Dockerfile                   # Container definition
└── aegis_sql_scripts.sql       # Database schema
```

## 🤖 Bot Commands

### User Commands
- `/start` - Initialize bot and show welcome message with instructions
- `/cancel` - Cancel current process and return to start
- `/resendpolicy` - Resend the generated insurance policy PDF
- `ready` - Start the document upload process (upload passport first)

### Admin Commands
- `/summary` - Get policy summary statistics
- `/failed` - View failed policies log
- `/status` - Get system status information

### Interactive Features
- **Photo Upload**: Upload passport and vehicle registration certificate photos
- **Data Confirmation**: Confirm extracted data with inline buttons
- **Price Confirmation**: Confirm the fixed $100 price for insurance
- **AI Chat**: General conversation with OpenAI-powered responses

## 🗄️ Database

### Azure SQL Server
The application uses **Azure SQL Server** as the primary database with encrypted connections and high availability.

### Database Tables

| Table | Description |
|-------|-------------|
| **Users** | Telegram users and their information |
| **Policies** | Generated insurance policies |
| **Passports** | User passport documents and data |
| **VRC** | Vehicle registration certificates |
| **Documents** | Uploaded document files and metadata |
| **Conversations** | Chat history and AI conversations |
| **AuditLogs** | System activity and security logs |
| **AdminUsers** | Admin user accounts and permissions |

## ⚙️ Configuration

### appsettings.Development.json
Development-specific configuration file that overrides base settings:

```json
{
  "Telegram": {
    "BotToken": "your_development_bot_token"
  },
  "OpenAI": {
    "ApiKey": "your_development_openai_key"
  },
  "Mindee": {
    "ApiKey": "your_development_mindee_key"
  },
  "ConnectionStrings": {
    "AzureSql": "your_development_connection_string"
  }
}
```



## 🐳 Docker & Deployment

### Docker Hub
- **Image:** `mahammadah/aegis-telegram-bot:latest`
- **Registry:** Docker Hub
- **Automated builds** from main branch



### Azure Deployment
- **Azure Container Instances** for serverless deployment
- **Azure SQL Database** for data storage


## 🚀 Quick Start

### Local Development
```bash
# Clone repository
git clone https://github.com/yourusername/aegis-telegram-bot.git
cd aegis-telegram-bot

# Configure development settings
cp src/Bot/appsettings.Development.json.example src/Bot/appsettings.Development.json
# Edit appsettings.Development.json with your credentials

# Run application
dotnet run --project src/Bot/Bot.csproj
```



## 🧪 Testing

### Unit Tests
```bash
# Run all tests
dotnet test tests/AegisBot.Tests/AegisBot.Tests.csproj
```

### Test Images
For testing document processing functionality, you can use the provided test images:
- **`passport-1.jpg`** - Sample passport document for OCR testing
- **`pl-vrc-1.jpg`** - Sample vehicle registration certificate for OCR testing

These images are included in the repository and can be used to test:
- Document upload functionality
- OCR processing with Mindee API
- Passport data extraction
- Vehicle registration data extraction



## 🔧 Technologies Used

- **.NET 8** - Framework
- **Clean Architecture** - Project structure
- **CQRS + MediatR** - Command/Query separation
- **Dapper** - Micro ORM for database access
- **Serilog** - Structured logging
- **OpenAI GPT-3.5** - AI chat and document processing
- **Mindee OCR** - Document text extraction
- **QuestPDF** - PDF generation
- **Azure SQL** - Database
- **Docker** - Containerization
- **Azure Container Instances** - Cloud deployment

## 🔒 Security

- Environment variables for all sensitive data
- Azure SQL with encrypted connections
- No hardcoded credentials in source code
- Audit logging for all operations
- Admin role-based access control

---

