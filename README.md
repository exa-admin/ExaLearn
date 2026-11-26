# ExaLearn — UK Curriculum Learning Platform (Years 3–11)

Pure **.NET 10 (ASP.NET Core Blazor Interactive Server + EF Core 10)** web application deployed on **Azure App Service (Linux F1 Free)** with **Azure SQL Database (`sqldb-exalearn-prod`)** using **Managed Identity (Entra ID)**.

## Core Features
- **Child Registration & Default Year:** When registering a child, they choose their UK school year (**Year 3 to Year 11**). Home automatically defaults to their registered year.
- **Yearly Curriculum (Years 3–11):** Covers **Maths, English, Science, Geography, History, and Computing** with annotated SVG diagrams, step-by-step worked examples, common exam pitfalls, and practice quizzes with a working pad.
- **IQ Test & Exam Score Prediction:** CAT4-aligned reasoning assessment across Verbal, Quantitative, Non-Verbal, and Spatial batteries reporting Standardised Age Score (SAS, mean 100) and predicted UK exam attainment.
- **This Week's Plan & Points → Pence Wallet (`1 pt = 1p`):** Parents pick lessons across subjects; completing lessons, quizzes, IQ tests, and the weekly plan earns points converted directly at `1 point = 1 pence (£0.01)`.
- **Parent Portal (PIN-Protected):** Build weekly plans, approve payouts, update child year or PIN, and reset progress per subject or full year with an audit trail.

## Configuring Google Gmail Sign-In (Azure App Service)
1. In **Google Cloud Console → APIs & Services → Credentials**, create an **OAuth 2.0 Client ID (Web application)**.
2. Add the Authorized Redirect URI:
   - Production: `https://app-exalearn-prod.azurewebsites.net/signin-google`
   - Local dev: `http://localhost:5180/signin-google`
3. In **Azure Portal → `app-exalearn-prod` → Environment variables → App settings**, add:
   - `Authentication__Google__ClientId` = `<your-google-client-id>`
   - `Authentication__Google__ClientSecret` = `<your-google-client-secret>`
4. Save & restart `app-exalearn-prod`. The **Continue with Google (Gmail)** button activates automatically.

## Local Development
```bash
dotnet run --project src/ExaLearn.Web/ExaLearn.Web.csproj
```
When `ConnectionStrings:Learning` is empty locally, ExaLearn automatically uses a local SQLite database (`exalearn-local.db`) and seeds all Years 3–11 lessons on first start.

## Azure Deployment
```bash
dotnet publish src/ExaLearn.Web/ExaLearn.Web.csproj -c Release -o /tmp/exalearn-publish
(cd /tmp/exalearn-publish && zip -rq /tmp/exalearn.zip .)
az webapp deploy -g rg-exalearn-prod -n app-exalearn-prod --src-path /tmp/exalearn.zip --type zip --restart true
```
