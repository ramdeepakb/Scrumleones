# Scrumleones

Full-stack application (.NET 8 + Angular 19) for generating and submitting an invoice processing report.

## Prerequisites

- .NET 8 SDK
- Node.js 20+
- SQL Server credentials (provided in your recruitment email)

## Quick Start

### 1. Configuration

Edit `src/Scrumleones.Web/appsettings.json`:

- `ConnectionStrings.DefaultConnection` — your SQL Server connection string
- `AppSettings.CandidateGuid` — your unique identifier (from recruitment email)

### 2. Backend

```bash
cd src/Scrumleones.Web
dotnet run
```

API available at `http://localhost:5000`. Swagger UI at `/swagger`.

### 3. Frontend

```bash
cd clients/scrumleones-ui
npm install
npm start
```

Angular app at `http://localhost:4200`, proxies API calls to the backend.

## Database

Remote SQL Server, read-only access. Contains invoice processing data across 5 tables: Vendors, Products, PurchaseOrders, PurchaseOrderLines, and Invoices.

You cannot modify the database. If data appears incorrect, the issue is in the application code.

## Report Template

The report template controlling report generation is served at:

```
https://interviewer.pocketauto.eu/templates/report-template.json
```

## Usage

1. **Load Report Preview** — generates the invoice processing report
2. **Submit Report** — sends the report for verification
3. The system responds with success or failure

## Project Structure

```
src/
  Scrumleones.Web/           — ASP.NET Core Minimal API
  Scrumleones.Application/   — Business logic, services, models
  Scrumleones.Data/          — EF Core entities, DbContext, repositories
clients/
  scrumleones-ui/            — Angular 19 frontend
```

## Goal

The application has issues preventing successful submission. Find and fix them so the report generates correctly and the submission is accepted. Query performance optimizations will be evaluated positively.
