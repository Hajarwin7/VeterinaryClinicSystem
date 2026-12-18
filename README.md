# Miniri Vet Clinic
### Veterinary Clinic Appointment & Patient Tracking System

**Student:** Hagar Mohammed  
**Student Number:** B241200553  
**Course / Section:** WEB PROGRAMLAMA — B  
**GitHub:** [Hajarwin7/VeterinaryClinicSystem](https://github.com/Hajarwin7/VeterinaryClinicSystem)

---

## About the Project

Miniri Vet Clinic is a web application developed with **ASP.NET Core MVC** to make veterinary clinic operations easier to manage in one place.

Pet owners can create accounts, register their pets, follow vaccination records and book appointments. Veterinarians can manage their assigned appointments and add examination notes. Administrators manage clinic information, services, veterinarians and appointment operations.

The project also includes a **REST API** and an authenticated **MCP server** with tools for appointment availability, vaccination schedules and appointment creation.

---

## Main Features

- **Clinic Management** — weekly working hours and service management.
- **Veterinarian Management** — veterinarian profiles, specialties, assigned services and availability.
- **Pet Profiles** — members can register and manage multiple pets, including species, breed, birth date, weight and optional photo.
- **Vaccination Records** — vaccine name, administration date, next dose and notes.
- **Appointment Booking** — select a pet, service, veterinarian when required, date and available time.
- **Appointment Workflow** — new appointments start as `Pending`; Admins and assigned veterinarians can approve or reject them.
- **Examination Notes** — veterinarians can add notes to completed appointments.
- **Appointment Search** — filter by status, date, veterinarian and service.
- **Role-Based Access** — separate permissions for Admin, Veterinarian and Member.
- **MCP Integration** — AI-assistant tools that use the application's existing service layer.

## User Roles

| Role | Main responsibilities |
|---|---|
| **Admin** | Manage clinic services, veterinarians, specialties, working hours, availability and appointment operations. |
| **Veterinarian** | View assigned appointments, approve/reject assigned appointments and record examination notes. |
| **Member** | Manage personal pets and vaccination records, book appointments and view personal appointments. |

### Admin Account

The required student account **`B241200553@sakarya.edu.tr`** is assigned the **Admin** role.

---

## Implemented Functionality

- **Web interface:** A responsive MVC front end built with Razor views, Bootstrap 5, HTML, CSS and JavaScript.
- **Data management:** Create, read, update and delete operations for services, veterinarians, pets, vaccination records and appointments. The system manages one clinic, with its working hours configured separately.
- **Validation:** Client-side and server-side validation protect data entry and business operations.
- **Accounts and administration:** ASP.NET Core Identity registration, an administration panel and three application roles: Admin, Veterinarian and Member.
- **Access control:** Members can access only their own pets and appointments. Veterinarians manage their assigned appointments, while Admins manage clinic operations.
- **Veterinary workflow:** Appointments are created with `Pending` status. Admins or the assigned veterinarian can approve or reject them, and veterinarians can add examination notes.
- **Appointment scheduling:** Availability checks take clinic working hours, veterinarian availability, existing appointments and service duration into account.
- **Data services:** The REST API uses LINQ queries, returns DTOs rather than entities and applies appropriate HTTP status codes.
- **AI integration:** The authenticated MCP server provides three tools, including appointment creation, and shares the application's service layer with MVC and the REST API.

---

## Technologies

- **Backend:** C#, ASP.NET Core MVC, .NET 10
- **Database:** SQL Server, Entity Framework Core (Code First & Migrations)
- **Authentication:** ASP.NET Core Identity
- **Queries:** LINQ
- **API:** ASP.NET Core Web API, DTOs, HTTP status codes
- **MCP:** ModelContextProtocol.AspNetCore, HTTP transport
- **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript, jQuery

---

## Database Design (ER Diagram)

The database is built with Entity Framework Core and SQL Server. The diagram below shows the main application entities and their relationships.

```mermaid
erDiagram
    AspNetUsers ||--o{ Pets : owns
    AspNetUsers ||--o| Veterinarians : "has profile"

    Pets ||--o{ Appointments : has
    Pets ||--o{ VaccinationRecords : has

    Services ||--o{ Appointments : selected_for
    Veterinarians o|--o{ Appointments : assigned_to

    Veterinarians ||--o{ VeterinarianAvailabilities : has
    Veterinarians ||--o{ VeterinarianServices : provides
    Services ||--o{ VeterinarianServices : assigned_to

    Veterinarians ||--o{ VeterinarianSpecialties : has
    Specialties ||--o{ VeterinarianSpecialties : assigned_to

    AspNetUsers {
        string Id PK
    }
    Pets {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        date DateOfBirth
        decimal Weight
        string PhotoPath
    }
    Veterinarians {
        int Id PK
        string UserId FK
        string Bio
        boolean IsActive
    }
    Services {
        int Id PK
        string Name
        string Description
        int Category
        int DurationMinutes
        decimal Price
        boolean IsActive
    }
    Specialties {
        int Id PK
        string Name
        string Description
        boolean IsActive
    }
    Appointments {
        int Id PK
        int PetId FK
        int ServiceId FK
        int VeterinarianId FK "nullable"
        datetime AppointmentDateTime
        int DurationMinutes
        decimal Price
        string Status
        string ExaminationNotes
    }
    VaccinationRecords {
        int Id PK
        int PetId FK
        string VaccineName
        date AdministeredDate
        date NextDoseDate
        string Notes
    }
    VeterinarianAvailabilities {
        int Id PK
        int VeterinarianId FK
        int DayOfWeek
        time StartTime
        time EndTime
        boolean IsActive
    }
    VeterinarianServices {
        int VeterinarianId PK, FK
        int ServiceId PK, FK
    }
    VeterinarianSpecialties {
        int VeterinarianId PK, FK
        int SpecialtyId PK, FK
    }
    ClinicWorkingHours {
        int Id PK
        int DayOfWeek
        time StartTime
        time EndTime
        boolean IsActive
    }
```

**Database notes**
- One Identity user can own multiple pets; a veterinarian profile is linked to an Identity user.
- Pets can have multiple appointments and vaccination records.
- Each appointment has a pet and a service. `VeterinarianId` is optional for services such as Grooming.
- Veterinarians and services, and veterinarians and specialties, are many-to-many relationships implemented with junction tables and composite primary keys.
- `ClinicWorkingHours` stores the weekly schedule for the single clinic.

---

## Application Screenshots

### Admin Panel
![Admin Panel](Images/AdminPanel.png)

### Appointment Booking
![Appointment Booking](Images/AppointmentBooking.png)

### Appointment Management
![Appointment Management](Images/AppointmentsManagement.png)

### Member Appointments
![Member Appointments](Images/MemberAppointments.png)

### Pet Profiles
![Member Pets](Images/MemberPets.png)

### Vaccination Records
![Vaccination Records](Images/VacRec.png)

---


## REST API

The appointment API is available under **`/api/appointments`**. It requires authentication and returns **DTOs**, not database entities. Role-based filtering ensures that users only receive appointments they are allowed to access.

| Method | Endpoint | Purpose |
|---|---|---|
| `GET` | `/api/appointments` | List appointments according to the current user's role. |
| `GET` | `/api/appointments/{id}` | Get one authorized appointment. |
| `GET` | `/api/appointments/search` | Search appointments with optional filters. |
| `POST` | `/api/appointments` | Create an appointment (Member role). |

### LINQ Search

The search endpoint supports combined optional query parameters:

`status`, `date`, `veterinarian`, `service`

**Example request**

```http
GET /api/appointments/search?status=Pending&date=2026-12-21
```

**Example response — `200 OK`**

```json
[
  {
    "id": 12,
    "petName": "Pamuk",
    "serviceName": "General Examination",
    "veterinarianName": "Dr. Example",
    "appointmentDateTime": "2026-12-21T10:00:00",
    "durationMinutes": 30,
    "price": 750.00,
    "status": "Pending"
  }
]
```

*The values above are sample data; the field names follow `AppointmentDto`.*

### Create Appointment

**Request**

```http
POST /api/appointments
Content-Type: application/json
```

```json
{
  "petId": 1,
  "serviceId": 2,
  "veterinarianId": 1,
  "appointmentDateTime": "2026-12-21T10:00:00"
}
```

The request body follows `CreateAppointmentDto`. For a service that does not require a veterinarian, `veterinarianId` can be `null`. A successful creation returns **`201 Created`** with the created appointment.

**HTTP status codes used:** `200 OK`, `201 Created`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict`.

---

## MCP Server & Tools

The project includes a **working MCP server** built with the official **ModelContextProtocol.AspNetCore** package. It exposes its tools through HTTP transport at **`/mcp`** and protects the endpoint with authorization. The endpoint follows the MCP protocol, so a compatible AI assistant or MCP client (for example, Claude Desktop or VS Code) can connect to it and discover and call the available tools. The server and its tools were tested successfully using **MCP Inspector**.

| MCP Tool | What it does |
|---|---|
| `get_available_slots` | Finds available appointment time slots for a service and date. |
| `get_pet_vaccination_schedule` | Gets vaccination history and upcoming doses for a pet belonging to the signed-in user. |
| `create_appointment` | Creates an appointment for the authenticated Member with `Pending` status; appointment conflicts are checked and the reason for rejection is returned. |

**Security & implementation**
- All three tools use the same application service layer as the MVC application and REST API, keeping business rules in one place.
- The vaccination tool verifies pet ownership before returning vaccination records.
- The appointment tool derives the owner ID from the authenticated user's claims and is restricted to the `Member` role.
- The MCP endpoint and availability tool require authentication.
- Successful MCP Inspector tests verified tool discovery and calls, appointment creation with `Pending` status, and rejection of an attempt to access another member's pet.

### MCP Inspector – Available Tools
![MCP Inspector – Available Tools](Images/MCPtool1.png)

### MCP Inspector – Tool Execution
![MCP Inspector – Tool Execution](Images/MCPtool2.png)

### MCP Inspector – Tool Results
![MCP Inspector – Tool Results](Images/MCPtool3.png)

---

## Run Locally

**Requirements:** .NET 10 SDK and SQL Server.

1. Clone the repository:

   ```bash
   git clone https://github.com/Hajarwin7/VeterinaryClinicSystem.git
   cd VeterinaryClinicSystem/VeterinaryClinicSystem
   ```

2. Set the database connection string with User Secrets:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_SERVER_CONNECTION_STRING"
   ```

3. Restore packages and apply migrations:

   ```bash
   dotnet restore
   dotnet ef database update
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

Use secure local configuration for administrator bootstrap credentials. **Do not commit passwords, connection-string secrets or API keys.**

---

### Web Programming Project
**Hagar Mohammed · Sakarya University**

[View the project on GitHub](https://github.com/Hajarwin7/VeterinaryClinicSystem)
