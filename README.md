# Case Study 1: Event Management System

Monolithic Web API + Angular + JWT

## 1. Problem Statement
Organizations need a platform to create, manage, and track events, registrations, and attendees.

## 2. System Overview
| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API |
| Frontend | Angular SPA |
| Authentication | JWT token-based authentication |
| Database | SQL Server or SQLite |

## 3. Core Modules
- User Management (Admin, Organizer, Attendee)
- Event Management
- Ticket Booking
- Payment and Registration Tracking

## 4. Functional Requirements
### User
- Register and login (JWT token generation)
- Profile update

### Event
- Create, update, and delete events
- Search and filter events

### Booking
- Register for an event
- View booked events and booking history

## 5. Non-Functional Requirements
- Secure API using JWT
- Responsive UI (Angular SPA)
- RESTful API design (status codes, consistent response structure)
- Reference recording: [.NET FS -S...Recording | Video](https://wipro365-my.sharepoint.com/personal/an20468171_wipro_com/_layouts/15/viewer.aspx?sourcedoc=%7B78fdeae9-36ea-4610-967d-98008c6d14ed%7D)

## 6. Architecture
### 6.1 High-Level Architecture
```mermaid
flowchart TD
    WB[Web Browser] --> A[Angular UI]
    A -->|HTTP + JWT| B[ASP.NET Core Web API]
    B --> C[Service Layer]
    C --> D[Data Access: EF Core or Repository]
    D --> E[SQL Database]
```

### 6.2 Detailed Architecture Diagram
```mermaid
flowchart TD
    subgraph FE[Angular Frontend]
        FE1[Login and Register]
        FE2[Event Listing]
        FE3[Booking UI]
        FE4[Profile]
    end

    FE -->|HTTP + JWT| API

    subgraph API[ASP.NET Core Web API]
        API1[Auth Controller]
        API2[Event Controller]
        API3[Booking Controller]
    end

    API --> SVC

    subgraph SVC[Service Layer]
        SVC1[Auth Service]
        SVC2[Event Service]
        SVC3[Booking Service]
        SVC4[Payment and Registration Service]
    end

    SVC --> DATA

    subgraph DATA[Data Access]
        DATA1[EF Core or Repository]
    end

    DATA --> DB[(SQL Database)]
```

SQL Database stores core tables:
- User
- Event
- Booking

## 7. Key Functional Flow
User login -> JWT generated -> token stored in Angular -> token sent with each API request -> API validates token -> request processed.

### 7.1 Functional Flow Diagram Steps (Event Registration and Booking)
1. User registers or logs in.
2. API validates credentials.
3. JWT token is generated.
4. Token is stored in Angular app.
5. User searches events.
6. Angular sends authenticated request with JWT.
7. API validates token.
8. Event details are fetched from database.
9. User books ticket.
10. Booking is saved in database.

### JWT Request Flow
```mermaid
sequenceDiagram
    participant U as User
    participant A as Angular UI
    participant W as Web API
    participant D as Database

    U->>A: Login with credentials
    A->>W: POST /auth/login
    W->>D: Validate user
    D-->>W: User valid
    W-->>A: JWT token
    A-->>U: Login success

    U->>A: Perform action (events/bookings)
    A->>W: API request with Bearer token
    W->>W: Validate JWT
    W->>D: Execute business operation
    D-->>W: Result
    W-->>A: JSON response
```

## 8. Key API Endpoints
| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | /auth/login | User login and JWT token generation | No |
| POST | /events | Create event | Yes |
| GET | /events | List and search events | Optional or Yes |
| POST | /bookings | Register booking for event | Yes |

Required endpoint strings:
- POST /auth/login
- POST /events
- GET /events
- POST /bookings

## 9. Sample Data Model
- User(UserId, Username, Role)
- Event(EventId, Title, Date, Location)
- Booking(BookingId, UserId, EventId)

### ER Diagram
```mermaid
erDiagram
    USER ||--o{ BOOKING : makes
    EVENT ||--o{ BOOKING : has

    USER {
        int UserId PK
        string Username
        string Role
    }

    EVENT {
        int EventId PK
        string Title
        datetime Date
        string Location
    }

    BOOKING {
        int BookingId PK
        int UserId FK
        int EventId FK
    }
```

## 10. Deployment View
Client browser -> Angular -> ASP.NET Core Web API (single service) -> Database.

```mermaid
flowchart LR
    C[Client Browser] --> NG[Angular SPA]
    NG --> API[ASP.NET Core Web API\nSingle Monolith Service]
    API --> DB[(SQL Server or SQLite)]
```

## 11. Project Creation Guide
This repository is currently a case-study blueprint. Use these steps to start implementation.

### 11.1 Prerequisites
- .NET SDK (current LTS)
- Node.js LTS and Angular CLI
- SQL Server (or SQLite for local development)

### 11.2 Suggested Build Order
1. Create backend API and JWT authentication first.
2. Add EF Core entities and database migrations.
3. Implement event and booking APIs.
4. Build Angular UI with auth, event listing, and booking pages.
5. Integrate API calls and route guards using JWT.

### 11.3 Recommended Initial Commands
```bash
# Backend
mkdir event-mgmt && cd event-mgmt
dotnet new webapi -n EventMgmt.Api

# Frontend
npm install -g @angular/cli
ng new event-mgmt-ui --routing --style=scss
```

## 12. Scope Note
This README defines architecture and requirements for the case study. The implementation codebase can now be developed from this blueprint.

## 13. Testing (TDD and Integration)
The backend now includes automated tests for auth, events, bookings, and core security services.

### 13.1 Test Project
- backend/tests/EventMgmt.Api.Tests

### 13.2 Covered Scenarios
- Auth integration tests:
    - login with valid credentials returns JWT token
    - login with invalid password returns 401
    - register and then login works for a new user
- Events integration tests:
    - get events returns seeded events
    - create event without token returns 401
    - create event with organizer token returns 201
- Booking integration tests:
    - create booking with valid attendee token returns 200
    - duplicate booking for same user and event returns 409
    - get my bookings returns created booking history
- Unit tests:
    - password hashing and verification behavior
    - JWT token generation includes identity and role claims

### 13.3 Run Tests
```bash
dotnet test backend/tests/EventMgmt.Api.Tests/EventMgmt.Api.Tests.csproj -v minimal
```

### 13.4 Latest Run Result
- Total: 12
- Passed: 12
- Failed: 0