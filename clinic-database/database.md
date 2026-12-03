# Clinic Appointment System — Database Documentation

## Scope

Beginner assignment: manage doctors, register patients, schedule appointments and view appointment records. Staff login is included. No roles, permissions, queues, triage, prescriptions or billing.

## Technology

MySQL 8.4, C#, ASP.NET Core MVC, Entity Framework Core, HTML/CSS/Bootstrap. Select a MySQL EF Core provider version compatible with the project's EF Core version.

## Installation

Run from the directory containing the SQL files, using an account authorized to create the database:

```bash
mysql -u root -p < schema.sql
mysql -u root -p < seed.sql
```

Run the seed once on a fresh database. Demo username: `admin`; password: `Admin@123`. Change this password before any real deployment. Use ASP.NET Core `PasswordHasher<TUser>.VerifyHashedPassword` to verify it, not a plain-text comparison.

## Data dictionary

All IDs are INT auto-increment primary keys. All tables have created_at and updated_at DATETIME fields maintained by MySQL.

| Table | Fields and rules |
|---|---|
| users | username (unique, required), password_hash (required), full_name (required), email (optional, unique), is_active (default 1) |
| doctors | doctor_code (unique), full_name, gender, specialization, phone (required); email (optional); is_active (default 1) |
| patients | patient_code (unique), full_name, gender, date_of_birth, phone (required); email and address (optional); is_active (default 1) |
| appointments | patient_id, doctor_id, created_by (required foreign keys); appointment_date, appointment_time, status (required); reason and notes (optional); occupied_slot (generated) |

See schema.sql for exact types, lengths and constraints, and erd.md for relationships.

## Workflow

1. Staff log in.
2. Manage doctors and search or register a patient.
3. Select an active patient and doctor, then choose a date and a 30-minute slot.
4. Create a Scheduled appointment.
5. After the visit, mark it Completed, Cancelled or No-Show as appropriate.
6. View appointment records filtered by patient, doctor, date or status.

## Business rules

- Deactivate users, doctors and patients using is_active; never hard-delete historical records. Cancel appointments rather than deleting them.
- Only active staff can log in; only active doctors and patients can be booked. Validate these rules in the application.
- Validate that new bookings are not in the past, birth dates are not in the future, and only Scheduled appointments can transition to a terminal status. These are application rules.
- Fixed slots start on the hour or half-hour. No doctor availability calendar is included.
- The generated occupied_slot is NULL for Cancelled and 1 otherwise. Its composite unique index prevents concurrent double bookings for a doctor. Catch duplicate-key errors and display a friendly message. Completed and No-Show bookings retain their slots.
- Use transactions where appropriate and restrict foreign-key deletion.

## EF Core mapping

Map DATE to DateOnly, TIME to TimeOnly (with a compatible provider), status to a string-backed enum (explicitly map No-Show), and is_active to bool. Map snake_case column names explicitly. Map occupied_slot as a nullable generated property using HasComputedColumnSql with stored: true, or omit it from the entity if using the supplied SQL schema. Do not write values to this column. Use the supplied schema as the database creation mechanism rather than running conflicting initial migrations.

## Verification checklist

- Four tables exist and demo login verifies.
- Valid appointments can be created and listed.
- Duplicate doctor/date/time bookings fail, including concurrent requests.
- Cancelling an appointment allows its slot to be booked again.
- Invalid foreign keys and invalid statuses fail.
- Deactivated records remain visible in historical appointments.

The SQL has been prepared for MySQL 8.4 but has not been executed against a live database in this environment.
