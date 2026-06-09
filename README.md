# minibank-vb-mysql

A desktop banking application built with **VB.NET Windows Forms** and **MySQL**. Supports user login, balance management, deposits, withdrawals, loan applications, and a full transaction history — all connected to a live MySQL database.

---

## Screenshots

| Dashboard |
![Dashboard](screenshots/dashboard.png) |

---

## Features

- Secure login with username and password (matched against MySQL `users` table)
- Live balance display with account ID
- Deposit and withdraw with instant balance update
- Apply for loans — amount is credited directly to balance
- Transaction history (last 20 entries) with date, type, and amount
- Logout and return to login screen

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | VB.NET Windows Forms |
| Database | MySQL 8.x |
| Connector | MySql.Data (MySQL Connector/NET) |
| IDE | Visual Studio 2019 / 2022 |

---

## Database Schema

Four tables: `users`, `accounts`, `loans`, `transactions`

```
users ──< accounts ──< transactions
                  └──< loans
```

Full schema with seed data is in `database/mini_bank.sql`.

---

## Setup Instructions

### 1. Database Setup

1. Open MySQL Workbench or any MySQL client
2. Run the SQL file:
```sql
   source /path/to/database/mini_bank.sql
```
   This creates the `mini_bank` database, all 4 tables, and inserts 5 sample users.

### 2. Configure Database Connection

Open `src/DBHelper.vb` and update the connection string with your MySQL credentials:

```vb
Private Shared connStr As String =
    "Server=localhost;Database=mini_bank;Uid=root;Pwd=YOUR_PASSWORD;"
```

### 3. Add MySQL Connector

In Visual Studio, add the NuGet package:
```
MySql.Data
```
Or via NuGet Package Manager Console:
```
Install-Package MySql.Data
```

### 4. Run

Open the project in Visual Studio and press **F5** to build and run.

---

## Sample Login Credentials

| Username | Password |
|---|---|
| Jiya | jiya123 |
| Rahul | rahul123 |
| Miya | miya123 |
| David | david123 |
| Eva | eva123 |

---

## Project Structure

```
mini-bank-vb-mysql/
├── src/
│   ├── Form1.vb       # Login form
│   ├── Dashboard.vb   # Banking dashboard (deposit, withdraw, loans, history)
│   └── DBHelper.vb    # MySQL connection helper
├── database/
│   └── mini_bank.sql  # Schema + seed data
├── docs/
│   └── DMIS_MP_WORD.docx
├── screenshots/
│   ├── login.png
│   └── dashboard.png
└── README.md
```

---

## Prerequisites

- Windows OS
- Visual Studio 2019 or later
- MySQL Server 8.x running locally
- MySql.Data NuGet package (`MySql.Data >= 8.0`)

---

## Notes

- Passwords are stored in plain text — this is an academic/learning project, not production-ready.
- Only the first account per user is loaded on the dashboard (one-to-one `user_id` → `account_id` constraint).