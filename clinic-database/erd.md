# Clinic Appointment System — ERD

```mermaid
erDiagram
    USERS ||--o{ APPOINTMENTS : creates
    DOCTORS ||--o{ APPOINTMENTS : receives
    PATIENTS ||--o{ APPOINTMENTS : books
    USERS {
        int id PK
        varchar username UK
        varchar password_hash
        varchar full_name
        varchar email UK
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    DOCTORS {
        int id PK
        varchar doctor_code UK
        varchar full_name
        varchar gender
        varchar specialization
        varchar phone
        varchar email
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    PATIENTS {
        int id PK
        varchar patient_code UK
        varchar full_name
        varchar gender
        date date_of_birth
        varchar phone
        varchar email
        varchar address
        boolean is_active
        datetime created_at
        datetime updated_at
    }
    APPOINTMENTS {
        int id PK
        int patient_id FK
        int doctor_id FK
        date appointment_date
        time appointment_time
        varchar status
        varchar reason
        text notes
        int created_by FK
        datetime created_at
        datetime updated_at
        int occupied_slot "Generated, nullable"
    }
```

All relationships are one-to-many with restricted deletion. The composite unique key on doctor, date, time and occupied_slot prevents double booking while allowing cancelled slots to be reused.
