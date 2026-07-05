// DebtPayment.cs
// Represents one payment event against a specific debt record.
// A debt can have multiple payments over time (partial or full).

using System;

namespace PersonalFinanceTracker
{
    /// <summary>
    /// Represents a single payment made against a debt (Assignment 2).
    /// Multiple payments can belong to one Debt via the DebtId foreign key.
    /// </summary>
    public class DebtPayment
    {
        public int      Id            { get; set; }   // Primary key (auto-set by DB)
        public int      DebtId        { get; set; }   // Foreign key → Debts.Id
        public decimal  PaymentAmount { get; set; }   // Amount paid in this payment
        public DateTime PaymentDate   { get; set; }   // Date the payment was recorded

        // Constructor: set sensible defaults
        public DebtPayment()
        {
            PaymentDate = DateTime.Today;
        }
    }
}
