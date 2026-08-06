# Hospital Appointment System (ASP.NET Web Forms + EF6 + SQL Server)

## What's included
- **Models/** — EF6 Code First entities: `User`, `Doctor`, `Appointment`
- **Migrations/Configuration.cs** — auto-creates the DB and seeds an admin
  account + 3 sample doctors the first time the app runs
- **Helpers/PasswordHelper.cs** — simple SHA256 password hashing
- **Site.Master** — shared layout with a role-aware nav bar (Bootstrap)
- **Pages:**
  - `Default.aspx` — home page
  - `Register.aspx` / `Login.aspx` — patient registration & login (Forms Auth)
  - `Doctors.aspx` — list of doctors; Admins can add/remove
  - `BookAppointment.aspx` — patients book with a doctor
  - `MyAppointments.aspx` — patients track their own appointment status
  - `ManageAppointments.aspx` — Admins confirm/cancel/complete appointments
- **Database/HospitalDB.sql** — optional manual schema script (you can skip
  this entirely and let EF create the DB for you — recommended, see below)

## How to set this up in Visual Studio

1. **Create the project**
   File → New → Project → **ASP.NET Web Application (.NET Framework)** →
   choose the **Web Forms** template. Name it `HospitalAppointmentSystem`.

2. **Copy in these files**
   Copy everything from this folder into your new project folder (overwrite
   `Web.config`, keep your `.csproj` as-is), then in Solution Explorer:
   Right-click project → Add → Existing Item → select all the copied files
   (`Models/`, `Migrations/`, `Helpers/`, `Site.Master`, all `.aspx`/`.aspx.cs`
   pages, `Database/`).

3. **Install NuGet packages** (Tools → NuGet Package Manager → Console):
   ```
   Install-Package EntityFramework -Version 6.4.4
   ```

4. **Set your connection string**
   Open `Web.config` and check the `Server=.` part under
   `<connectionStrings>` — change it if your SQL Server instance has a
   different name (e.g. `.\SQLEXPRESS`).

5. **Run the project (F5)**
   On first run, Entity Framework will automatically:
   - Create the `HospitalDB` database
   - Create all tables
   - Seed an admin account: **username `admin`, password `Admin@123`**
   - Seed 3 sample doctors

   You do **not** need to run `HospitalDB.sql` manually — it's there only
   as a reference / alternative if you'd rather create the schema by hand
   in SSMS (see the note inside that file about the admin password).

6. **Try it out**
   - Log in as `admin` / `Admin@123` → go to "Manage Appointments" or "Doctors"
   - Register a new patient account → log in → "Book Appointment"
   - Log back in as admin to confirm/cancel/complete that appointment
   - Log back in as the patient → "My Appointments" to see the status change

## Extending it further (ideas)
- Add email notifications when an appointment status changes
- Add doctor availability/time-slot validation (block double-booking)
- Add a patient profile/edit page
- Add pagination and search/filter to the appointments grids
- Swap SHA256 hashing for `BCrypt.Net` for stronger password storage
