# Design Report — Personal Finance Tracker
## CSE-3200 | Assignment 1 + Assignment 2

---

## Assignment 1 — Personal Finance Tracker

### Objective
Build a beginner-friendly C# Windows Forms application that allows users to record income and expense transactions in memory, calculate summary totals, and manage a transaction list using a DataGridView.

### Features
- Add transactions (Income / Expense) with amount, category, date, and notes
- Real-time summary: Total Income, Total Expenses, Net Balance
- Color-coded balance (green if positive, red if negative)
- DataGridView shows all transactions with row highlighting
- Delete selected transaction with confirmation
- All data stored in-memory using `List<Transaction>` (no database)

### UI Layout
```
┌──────────────── Header ─────────────────────────────┐
│  [ Income Card ]  [ Expenses Card ]  [ Balance Card ]│
├──────────────────────────────────────────────────────┤
│  Add Transaction Panel  │  Transaction History Grid  │
│  (left, 268px wide)     │  (right, 580px wide)       │
└──────────────────────────────────────────────────────┘
```

### Validation Rules
- Amount cannot be empty
- Amount must be a valid decimal > 0
- Category and Type must be selected

### Class Design

```
+---------------------+
| Transaction         |
+---------------------+
| Date : DateTime     |
| Type : string       |
| Category : string   |
| Amount : decimal    |
| Notes : string      |
+---------------------+
```

### Limitations
- Data is lost when the application closes (no persistence)
- No editing of existing transactions
- No filtering or search

---

## Assignment 2 — Debt Management Module

### Objective
Extend Assignment 1 with a full Debt Management system that allows tracking of debts (money owed or owed to you), making partial/full payments, computing status automatically, and storing all data persistently in a SQLite database.

### New Features Added
- Add debt records (creditor/debtor name, amount, interest rate, due date, type)
- View all debts in a DataGridView with color-coded status rows
- Make partial or full payments via a modal form with real-time preview
- Delete debts (cascade-deletes all related payments)
- Automatic status computation: Pending / Overdue / Paid
- Summary bar showing Total Debt, Total Owed to Me, Net Position
- All debt data persisted in a local SQLite file (`finance_tracker.db`)

### UI Layout (Debt Tracker Tab)
```
┌──────────────────────────────────────────────────────┐
│  [ Finance Tab ]      [ Debt Tracker Tab ]           │
├──────────────────────────────────────────────────────┤
│  Add Debt Panel (left) │  Debt Records Grid (right)  │
│  - Name                │  - Name, Type               │
│  - Amount              │  - Original Amount           │
│  - Interest Rate       │  - Amount Paid               │
│  - Due Date            │  - Outstanding               │
│  - Debt Type           │  - Due Date, Status          │
│  - [+ Add Debt]        │  [Make Payment] [Delete]     │
├──────────────────────────────────────────────────────┤
│  Summary: Total Debt | Total Owed to Me | Net        │
└──────────────────────────────────────────────────────┘
```

### Database Storage
- Engine: SQLite via `System.Data.SQLite` NuGet package
- File: `finance_tracker.db` stored next to the `.exe`
- Tables:

**Debts**
| Column | Type | Notes |
|---|---|---|
| Id | INTEGER PK | Auto-increment |
| Name | TEXT | Creditor/Debtor |
| Type | TEXT | "I Owe" / "Owed to Me" |
| OriginalAmount | REAL | Full debt value |
| InterestRate | REAL | Annual % |
| AmountPaid | REAL | Cumulative payments |
| DueDate | TEXT | ISO format yyyy-MM-dd |

**DebtPayments**
| Column | Type | Notes |
|---|---|---|
| Id | INTEGER PK | Auto-increment |
| DebtId | INTEGER FK | References Debts.Id |
| PaymentAmount | REAL | Amount of this payment |
| PaymentDate | TEXT | ISO format yyyy-MM-dd |

### Class Design

```
+------------------+          +------------------+
| Debt             |  1 --- * | DebtPayment      |
+------------------+          +------------------+
| Id               |          | Id               |
| Name             |          | DebtId           |
| Type             |          | PaymentAmount    |
| OriginalAmount   |          | PaymentDate      |
| InterestRate     |          +------------------+
| AmountPaid       |
| DueDate          |
+------------------+
| Outstanding      |  ← computed: OriginalAmount - AmountPaid
| Status           |  ← computed: Paid / Overdue / Pending
+------------------+

+----------------------+
| DebtRepository       |
+----------------------+
| InitializeDatabase() |
| AddDebt()            |
| GetAllDebts()        |
| GetDebtById()        |
| DeleteDebt()         |
| AddPayment()         |
| GetTotalDebt...()    |
| GetTotalOwedToMe()   |
| GetNetDebtPosition() |
+----------------------+

+---------------------+
| DebtPaymentForm     |  (modal child Form)
+---------------------+
| constructor(repo,id)|
| txtPaymentAmount    |
| dtpPaymentDate      |
| lblPreview          |  ← real-time outstanding preview
| BtnConfirmPayment   |
+---------------------+
```

### Validation Rules
| Field | Rule |
|---|---|
| Name | Cannot be empty |
| Amount | Must be decimal > 0 |
| Interest Rate | Must be decimal 0–100 |
| Debt Type | Must be "I Owe" or "Owed to Me" |
| Payment Amount | Must be decimal > 0 and ≤ Outstanding |

### Status Computation Logic
```
Outstanding = OriginalAmount - AmountPaid

if Outstanding <= 0   → Status = "Paid"
else if DueDate < Today → Status = "Overdue"
else                  → Status = "Pending"
```

Row colors in grid:
- **Overdue** → Light red background
- **Paid** → Light green background
- **Pending** → Default white

### Payment Lifecycle
1. User selects a debt row in the grid
2. Clicks "Make Payment" → DebtPaymentForm opens as modal
3. User types amount → real-time preview updates (e.g., "After payment: Outstanding = ৳ 35,000.00")
4. User confirms → DebtPayment record inserted into DB
5. Debts.AmountPaid += PaymentAmount (atomic DB transaction)
6. Main grid refreshes → Outstanding decreases, Status may change to Paid

### Summary Bar
```
Net Debt Position = Total Owed to Me − Total Debt Outstanding

Positive → green (others owe you more than you owe)
Negative → red   (you owe more than you are owed)
Zero     → blue  (balanced)
```

### Architecture Note
- **Assignment 1** transactions remain in-memory (`List<Transaction>`) — no database, by design.
- **Assignment 2** debt data uses SQLite for persistent storage, as required.
- Both modules live in the same Windows Forms project, separated by two TabControl tabs.

### Limitations
- No interest auto-calculation applied to outstanding (interest rate stored for reference)
- No multi-currency support
- No export to PDF/Excel
- Payment history list not shown in the UI (stored in DB but not displayed)

### Conclusion
Assignment 2 adds a complete, persistent Debt Management module to the existing Personal Finance Tracker. The clean tab-based layout ensures that Assignment 1 remains fully functional while Assignment 2 introduces SQLite storage, modal payment forms, real-time previews, and automatic status tracking.
