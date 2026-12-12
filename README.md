# Selenium C# Automation Framework

## 📌 Overview

This project is a test automation framework built with **C# and Selenium WebDriver**. Its purpose is to provide a reusable and maintainable structure for automating web application testing.

## 🛠️ Technologies

- C#
- Selenium WebDriver
- .NET
- Git & GitHub

## 📂 Project Structure

```text
qa-cs-framework/
├── Pages/
├── Tests/
├── TestData/
├── Utilities/
├── Drivers/
├── Configuration/
├── appsettings.json
└── qa-cs-framework.csproj
```

*Note: Project structure may vary depending on the framework implementation.*

## ⚙️ Prerequisites

Before running the project, make sure you have installed:

- .NET SDK
- At least one supported browser: Firefox, Chrome or Microsoft Edge
- Selenium WebDriver dependencies

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/xjoule42/qa-cs-framework.git
```

### 2. Navigate to the project directory

```bash
cd qa-cs-framework
```

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Build the project

```bash
dotnet build
```

### 5. Run automated tests

```bash
dotnet test
```

## 🎯 Project Goals

- Implement reusable automation components.
- Improve test maintainability.
- Apply automation best practices.
- Support scalable UI test automation.

## 📌 Future Improvements

- Integrate test reporting.
- Add logging capabilities.
- Configure CI/CD with GitHub Actions.
- Expand test coverage.

## 👨‍💻 Author

**Julio Soto**

QA Automation Engineer

---

*This project is part of my continuous learning and professional development in software test automation.*

## Test configuration

`appsettings.json` is copied to the build output. Environment variables override JSON values at test-process startup.

| JSON key | Environment variable | Default |
| --- | --- | --- |
| BaseUrl | QA_BASE_URL | https://www.saucedemo.com/ |
| Browser | QA_BROWSER | firefox |
| Headless | QA_HEADLESS | false |
| WaitSeconds | QA_WAIT_SECONDS | 10 |
| Username | QA_USERNAME | standard_user |
| Password | QA_PASSWORD | secret_sauce |
| TaxRate | QA_TAX_RATE | 0.08 |

Firefox, Chrome and Microsoft Edge are supported. Firefox remains the default. Headless mode uses a 1920x1080 window. Boolean overrides accept true or false; use a decimal point for tax rates. Invalid settings fail during initialization. The credentials in JSON are public Sauce Demo fixtures; never commit real credentials. Use environment variables for private credentials. Alternate environments must provide compatible routes, products, users (including the locked user), error messages and tax behavior. Negative login fixtures assume the configured credentials differ from the intentionally invalid values.

### Headless smoke tests (PowerShell)

```powershell
$env:QA_HEADLESS = "true"
dotnet test --filter "TestCategory=Smoke"
Remove-Item Env:QA_HEADLESS
```

### Headless smoke tests (Bash)

```bash
QA_HEADLESS=true dotnet test --filter "TestCategory=Smoke"
```

## Cross-browser execution

`Drivers/WebDriverFactory.cs` creates the selected browser using Selenium WebDriver. Selenium Manager can resolve compatible drivers when needed; install the selected browser and allow driver downloads or provide compatible drivers on PATH. No additional NuGet packages are required.

PowerShell:

```powershell
$env:QA_BROWSER = "chrome"
dotnet test --filter "TestCategory=Smoke"
$env:QA_BROWSER = "edge"
dotnet test --filter "TestCategory=Smoke"
Remove-Item Env:QA_BROWSER
```

Bash:

```bash
QA_BROWSER=chrome dotnet test --filter 'TestCategory=Smoke'
QA_BROWSER=edge QA_HEADLESS=true dotnet test --filter 'TestCategory=Smoke'
```

Run the full suite once per browser by omitting the filter. Each test process selects one browser; simultaneous cross-browser execution is not implemented yet.
