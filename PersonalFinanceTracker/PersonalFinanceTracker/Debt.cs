// Debt.cs
// Represents a single debt record — either money I owe or money owed to me.
// Outstanding and Status are computed automatically from the stored data.

using System;

namespace PersonalFinanceTracker
{
    /// <summary>
    /// Represents one debt record in the Debt Management module (Assignment 2).
    /// Type is either "I Owe" or "Owed to Me".
    /// </summary>
    public class Debt
    {
        // ── Stored properties (persisted in the database) ─────────────
        public int     Id             { get; set; }
        public string  Name           { get; set; }   // Creditor or debtor name
        public string  Type           { get; set; }   // "I Owe" | "Owed to Me"
        public decimal OriginalAmount { get; set; }   // Full debt amount
        public decimal InterestRate   { get; set; }   // Annual interest rate (%)
        public decimal AmountPaid     { get; set; }   // Total payments made so far
        public DateTime DueDate       { get; set; }   // Repayment deadline

        // ── Computed properties (calculated at runtime, not stored) ────

        /// <summary>
        /// How much is still owed = OriginalAmount minus payments made.
        /// Will never go below 0 to avoid negative display issues.
        /// </summary>
        public decimal Outstanding
        {
            get
            {
                decimal val = OriginalAmount - AmountPaid;
                return val < 0 ? 0 : val;
            }
        }

        /// <summary>
        /// Automatically computed status:
        ///   "Paid"    — outstanding is zero
        ///   "Overdue" — past due date and still has balance
        ///   "Pending" — not yet due and still has balance
        /// </summary>
        public string Status
        {
            get
            {
                if (Outstanding <= 0)                        return "Paid";
                if (DueDate.Date < DateTime.Today)           return "Overdue";
                return "Pending";
            }
        }

        // Constructor: initialize strings to avoid null reference issues
        public Debt()
        {
            Name = string.Empty;
            Type = "I Owe";
        }
    }
}
