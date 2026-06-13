# AI-Powered Personal Finance Tracker

A RESTful API built with ASP.NET Core that helps users track transactions, 
manage budgets, and get AI-powered spending insights.

## Features
- JWT Authentication (register/login)
- Transaction management with AI auto-categorization
- Spending analytics by category
- Monthly spending summaries
- Budget tracking and budget vs actual comparison
- Global error handling middleware
- Input validation

## Tech Stack
- ASP.NET Core 9
- Entity Framework Core
- PostgreSQL
- Groq LLM API (Llama 3)
- BCrypt password hashing
- JWT authentication

## Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL

### Setup
1. Clone the repository
2. Copy `appsettings.example.json` to `appsettings.json`
3. Fill in your database connection string and API keys
4. Run migrations: `dotnet ef database update`
5. Run the app: `dotnet run`

## API Endpoints

### Auth
- POST /api/auth/register
- POST /api/auth/login

### Transactions
- POST /api/transactions
- GET /api/transactions
- GET /api/transactions/{id}
- DELETE /api/transactions/{id}

### Analytics
- GET /api/analytics
- GET /api/analytics/monthly

### Budgets
- POST /api/budget
- GET /api/budget