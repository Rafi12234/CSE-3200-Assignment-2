# Demo Video Script
## Personal Finance Tracker — Assignment 1 + Assignment 2

---

## PART 1 — Application Start & Overview

**[NARRATE]**
"Welcome to the Personal Finance Tracker — an application built with C# Windows Forms for CSE-3200 Assignment 1 and Assignment 2."

**[ACTION]**
- Launch the application (`PersonalFinanceTracker.exe`)
- The app opens centered on screen with the title "Personal Finance Tracker"

**[NARRATE]**
"You can see the application now has two tabs: Finance — which is the original Assignment 1 module — and Debt Tracker — the new Assignment 2 module."

---

## PART 2 — Assignment 1: Finance Tab (Still Working)

**[ACTION]**
- Click on the **Finance** tab to confirm it is active

**[NARRATE]**
"The Finance tab is exactly as it was in Assignment 1. All features remain working."

**[ACTION]**
- Type `25000` in the Amount field
- Select **Income** radio button
- Select **Salary** from the Category dropdown
- Click **+ Add Transaction**

**[NARRATE]**
"The transaction appears in the grid. Total Income updates to ৳ 25,000.00 and Net Balance shows green."

**[ACTION]**
- Type `3500` in the Amount field
- Select **Expense**
- Select **Food**
- Click **+ Add Transaction**

**[NARRATE]**
"Expense added. Net Balance is now ৳ 21,500.00."

**[ACTION]**
- Click on the Expense row in the grid
- Click **Delete Selected Transaction**
- Click **Yes** on the confirmation dialog

**[NARRATE]**
"Transaction deleted. Summary updates automatically. Assignment 1 is fully functional."

---

## PART 3 — Debt Tracker Tab Introduction

**[ACTION]**
- Click on the **Debt Tracker** tab

**[NARRATE]**
"This is the Assignment 2 Debt Management Module. On the left, we have the Add Debt form. On the right, the Debt Records grid. At the bottom is the summary bar."

---

## PART 4 — Adding a Pending Debt (I Owe)

**[ACTION]**
- In the **Creditor / Debtor Name** field, type: `Rahim Bhai`
- In **Total Debt Amount**, type: `50000`
- In **Interest Rate (%)**, type: `5`
- Set **Due Date** to a future date (e.g., 3 months ahead)
- In **Debt Type**, select: `I Owe`
- Click **+ Add Debt**

**[NARRATE]**
"A new debt record appears in the grid. The status shows 'Pending' because the due date is in the future. The Original Amount is ৳ 50,000.00 and Outstanding is ৳ 50,000.00."

**[POINT OUT]**
- Summary bar: Total Debt Outstanding = ৳ 50,000.00
- Total Owed to Me = ৳ 0.00
- Net Debt Position = -৳ 50,000.00 (shown in red)

---

## PART 5 — Making a Partial Payment

**[ACTION]**
- Click on the **Rahim Bhai** row in the grid to select it
- Click **Make Payment**

**[NARRATE]**
"The payment form opens. It shows the debt name and current outstanding balance: ৳ 50,000.00"

**[ACTION]**
- In **Payment Amount**, type: `10000`

**[NARRATE]**
"Notice the real-time preview label updates immediately: 'After payment: Outstanding = ৳ 40,000.00'"

**[ACTION]**
- Leave Payment Date as today
- Click **Confirm Payment**

**[NARRATE]**
"The payment is saved to the database. Back in the main grid, Amount Paid is now ৳ 10,000.00 and Outstanding is ৳ 40,000.00. Status remains Pending."

---

## PART 6 — Making a Full Payment

**[ACTION]**
- With **Rahim Bhai** still selected, click **Make Payment** again
- In Payment Amount, type: `40000`

**[NARRATE]**
"Real-time preview: 'After payment: Outstanding = ৳ 0.00' — shown in green."

**[ACTION]**
- Click **Confirm Payment**

**[NARRATE]**
"The grid now shows: Outstanding = ৳ 0.00, Status = 'Paid'. The row is highlighted in light green. Total Debt Outstanding in the summary bar drops to ৳ 0.00."

---

## PART 7 — Overdue Debt Demo

**[ACTION]**
- Fill in the Add Debt form:
  - Name: `Past Loan`
  - Amount: `15000`
  - Interest Rate: `3`
  - Due Date: Set to **any past date** (e.g., last month)
  - Type: `I Owe`
- Click **+ Add Debt**

**[NARRATE]**
"Because the due date has already passed and there is an outstanding balance, the status is automatically computed as 'Overdue'. The row is highlighted in light red."

**[POINT OUT]**
- Summary bar updates: Total Debt Outstanding = ৳ 15,000.00
- Net Debt Position = -৳ 15,000.00 (red)

---

## PART 8 — Owed to Me Debt

**[ACTION]**
- Fill in the Add Debt form:
  - Name: `Karim`
  - Amount: `8000`
  - Interest Rate: `0`
  - Due Date: future date
  - Type: `Owed to Me`
- Click **+ Add Debt**

**[NARRATE]**
"'Owed to Me' debts track money that others owe you."

**[POINT OUT]**
- Summary bar: Total Owed to Me = ৳ 8,000.00
- Net Debt Position = ৳ 8,000.00 - ৳ 15,000.00 = -৳ 7,000.00

---

## PART 9 — Deleting a Debt

**[ACTION]**
- Click on the **Past Loan** row
- Click **Delete Debt**
- Click **Yes** on the confirmation dialog

**[NARRATE]**
"The debt and all its payment records are deleted from the database. The grid and summary bar refresh instantly."

---

## PART 10 — Database Storage Explanation

**[NARRATE]**
"All debt data is stored persistently in a local SQLite database file named `finance_tracker.db`, located next to the application executable."

**[ACTION]** *(Optional: open File Explorer to show the .db file next to the .exe)*

**[NARRATE]**
"Even if you close and reopen the application, all debt records remain. This is different from Assignment 1 transactions, which are stored in memory only as per the original assignment requirements."

---

## PART 11 — Closing Summary

**[NARRATE]**
"To summarize what was demonstrated:
- The Finance tab (Assignment 1) works exactly as before — no features broken
- The Debt Tracker tab (Assignment 2) adds persistent debt management
- Debts can be Pending, Overdue, or Paid — computed automatically
- Partial and full payments are supported with real-time preview
- All debt data is stored in a SQLite database
- The summary bar always shows the current financial position"

**[END]**
