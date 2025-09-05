# Big Tester - Fullstack Application

A modern fullstack application built with Angular and .NET, following enterprise-grade best practices.

## Architecture

### Frontend (Angular)
- **Framework**: Angular 20+ with standalone components
- **Styling**: Tailwind CSS
- **State Management**: Angular Signals
- **Architecture**: Feature-based modular structure (Core, Shared, Features)
- **Best Practices**: OnPush change detection, reactive patterns, clean architecture

### Backend (.NET)
- **Framework**: .NET 9 Web API
- **Architecture**: Clean Architecture with CQRS patterns
- **Layers**: Domain, Application, Infrastructure, Presentation
- **Features**: Dependency Injection, async/await patterns, proper error handling

## Project Structure

```
big-tester/
├── client/                 # Angular application
│   └── src/
│       └── app/
│           ├── core/       # Singleton services, guards
│           ├── shared/     # Shared components, pipes, directives
│           └── features/   # Feature modules
├── server/                 # .NET Web API
│   ├── BigTester.Api/      # Presentation layer
│   ├── BigTester.Application/ # Application layer
│   ├── BigTester.Domain/   # Domain layer
│   └── BigTester.Infrastructure/ # Infrastructure layer
└── .github/               # CI/CD workflows
```

## Getting Started

### Prerequisites
- Node.js 18+ and npm
- .NET 9 SDK
- Angular CLI: `npm install -g @angular/cli`

### Development Setup

#### Frontend (Angular)
```bash
cd client
npm install
ng serve
```
The application will be available at `http://localhost:4200`

#### Backend (.NET)
```bash
cd server
dotnet restore
dotnet run --project BigTester.Api
```
The API will be available at `https://localhost:5001` or `http://localhost:5000`

## Available Scripts

### Client
- `npm start` - Start development server
- `npm run build` - Build for production
- `npm run test` - Run unit tests
- `npm run lint` - Lint code

### Server
- `dotnet run` - Start development server
- `dotnet build` - Build solution
- `dotnet test` - Run tests

## Features

- ✅ Clean Architecture implementation
- ✅ Responsive design with Tailwind CSS
- ✅ Modern Angular patterns (Signals, OnPush)
- ✅ CORS configuration for development
- ✅ Async/await throughout the stack
- ✅ Proper error handling
- ✅ TypeScript strict mode
- ✅ Nullable reference types (.NET)

## API Endpoints

- `GET /api/weatherforecast` - Get all weather forecasts
- `GET /api/weatherforecast/{id}` - Get weather forecast by ID
- `POST /api/weatherforecast` - Create new weather forecast

## Contributing

1. Follow the established coding standards
2. Use proper commit message conventions
3. Ensure all tests pass before submitting PR
4. Follow the Angular and .NET best practices outlined in the codebase

## License

This project is licensed under the MIT License.
