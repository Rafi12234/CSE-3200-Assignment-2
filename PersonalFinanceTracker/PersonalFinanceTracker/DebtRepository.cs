// DebtRepository.cs
// All database operations for the Debt Management module (Assignment 2).
// Uses System.Data.SQLite to store debt and payment records in a local .db file.
// The database file "finance_tracker.db" is created automatically next to the .exe.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace PersonalFinanceTracker
{
    /// <summary>
    /// Handles all SQLite database operations for debts and payments.
    /// Call InitializeDatabase() once at startup before any other methods.
    /// </summary>
    public class DebtRepository
    {
        // ── Database file path ─────────────────────────────────────────
        // Stored in the same folder as the running .exe for simplicity.
        private readonly string _dbPath;
        private readonly string _connectionString;

        public DebtRepository()
        {
            // Place the .db file next to the executable
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            _dbPath = Path.Combine(exeDir, "finance_tracker.db");
            _connectionString = "Data Source=" + _dbPath + ";Version=3;";
        }

        // ─────────────────────────────────────────────────────────────
        //  DATABASE INITIALIZATION
        //  Creates the .db file and tables if they don't already exist.
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Creates the SQLite database file and the Debts / DebtPayments tables
        /// if they do not already exist. Safe to call multiple times.
        /// </summary>
        public void InitializeDatabase()
        {
            // SQLiteConnection.CreateFile creates an empty db if not present
            if (!File.Exists(_dbPath))
                SQLiteConnection.CreateFile(_dbPath);

            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // ── Create Debts table ─────────────────────────────────
                string createDebts = @"
                    CREATE TABLE IF NOT EXISTS Debts (
                        Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name           TEXT    NOT NULL,
                        Type           TEXT    NOT NULL,
                        OriginalAmount REAL    NOT NULL,
                        InterestRate   REAL    NOT NULL,
                        AmountPaid     REAL    NOT NULL DEFAULT 0,
                        DueDate        TEXT    NOT NULL
                    );";

                // ── Create DebtPayments table ──────────────────────────
                string createPayments = @"
                    CREATE TABLE IF NOT EXISTS DebtPayments (
                        Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                        DebtId        INTEGER NOT NULL,
                        PaymentAmount REAL    NOT NULL,
                        PaymentDate   TEXT    NOT NULL,
                        FOREIGN KEY(DebtId) REFERENCES Debts(Id)
                    );";

                using (SQLiteCommand cmd = new SQLiteCommand(conn))
                {
                    cmd.CommandText = createDebts;
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = createPayments;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  ADD DEBT
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Inserts a new debt record into the Debts table.
        /// AmountPaid starts at 0 for every new debt.
        /// </summary>
        public void AddDebt(Debt debt)
        {
            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Debts (Name, Type, OriginalAmount, InterestRate, AmountPaid, DueDate)
                    VALUES (@Name, @Type, @OriginalAmount, @InterestRate, 0, @DueDate);";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name",           debt.Name);
                    cmd.Parameters.AddWithValue("@Type",           debt.Type);
                    cmd.Parameters.AddWithValue("@OriginalAmount", (double)debt.OriginalAmount);
                    cmd.Parameters.AddWithValue("@InterestRate",   (double)debt.InterestRate);
                    // Store date as ISO string: "yyyy-MM-dd"
                    cmd.Parameters.AddWithValue("@DueDate",        debt.DueDate.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  GET ALL DEBTS
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Returns every debt from the database as a List of Debt objects.
        /// Outstanding and Status are computed automatically by the Debt class.
        /// </summary>
        public List<Debt> GetAllDebts()
        {
            List<Debt> list = new List<Debt>();

            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Name, Type, OriginalAmount, InterestRate, AmountPaid, DueDate FROM Debts;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Debt d = new Debt();
                        d.Id             = reader.GetInt32(0);
                        d.Name           = reader.GetString(1);
                        d.Type           = reader.GetString(2);
                        d.OriginalAmount = (decimal)reader.GetDouble(3);
                        d.InterestRate   = (decimal)reader.GetDouble(4);
                        d.AmountPaid     = (decimal)reader.GetDouble(5);
                        d.DueDate        = DateTime.Parse(reader.GetString(6));
                        list.Add(d);
                    }
                }
            }

            return list;
        }

        // ─────────────────────────────────────────────────────────────
        //  GET DEBT BY ID
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Retrieves a single Debt by its primary key.
        /// Returns null if no matching record is found.
        /// </summary>
        public Debt GetDebtById(int id)
        {
            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Name, Type, OriginalAmount, InterestRate, AmountPaid, DueDate FROM Debts WHERE Id = @Id;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Debt d = new Debt();
                            d.Id             = reader.GetInt32(0);
                            d.Name           = reader.GetString(1);
                            d.Type           = reader.GetString(2);
                            d.OriginalAmount = (decimal)reader.GetDouble(3);
                            d.InterestRate   = (decimal)reader.GetDouble(4);
                            d.AmountPaid     = (decimal)reader.GetDouble(5);
                            d.DueDate        = DateTime.Parse(reader.GetString(6));
                            return d;
                        }
                    }
                }
            }

            return null; // Not found
        }

        // ─────────────────────────────────────────────────────────────
        //  DELETE DEBT
        //  Deletes the debt AND all associated payment records.
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Deletes a debt and all of its related payment records from the database.
        /// </summary>
        public void DeleteDebt(int debtId)
        {
            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // Delete child payments first (foreign key integrity)
                using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM DebtPayments WHERE DebtId = @Id;", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", debtId);
                    cmd.ExecuteNonQuery();
                }

                // Then delete the parent debt record
                using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Debts WHERE Id = @Id;", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", debtId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  ADD PAYMENT
        //  Inserts a payment row AND updates Debts.AmountPaid atomically.
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Records a payment in DebtPayments table and updates AmountPaid in Debts table.
        /// Both operations happen in the same database transaction for safety.
        /// </summary>
        public void AddPayment(DebtPayment payment)
        {
            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // Use a DB transaction so both INSERT + UPDATE happen together
                using (SQLiteTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Step 1: Insert the payment record
                        string insertSql = @"
                            INSERT INTO DebtPayments (DebtId, PaymentAmount, PaymentDate)
                            VALUES (@DebtId, @Amount, @Date);";

                        using (SQLiteCommand cmd = new SQLiteCommand(insertSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@DebtId", payment.DebtId);
                            cmd.Parameters.AddWithValue("@Amount", (double)payment.PaymentAmount);
                            cmd.Parameters.AddWithValue("@Date",   payment.PaymentDate.ToString("yyyy-MM-dd"));
                            cmd.ExecuteNonQuery();
                        }

                        // Step 2: Add the payment to AmountPaid in the Debts row
                        string updateSql = @"
                            UPDATE Debts
                            SET AmountPaid = AmountPaid + @Amount
                            WHERE Id = @DebtId;";

                        using (SQLiteCommand cmd = new SQLiteCommand(updateSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Amount", (double)payment.PaymentAmount);
                            cmd.Parameters.AddWithValue("@DebtId", payment.DebtId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw; // Re-throw so the caller can handle/display the error
                    }
                }
            }
        }

        // ─────────────────────────────────────────────────────────────
        //  SUMMARY CALCULATIONS
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Returns the total outstanding balance for all "I Owe" debts.
        /// </summary>
        public decimal GetTotalDebtOutstanding()
        {
            return GetOutstandingByType("I Owe");
        }

        /// <summary>
        /// Returns the total outstanding balance for all "Owed to Me" debts.
        /// </summary>
        public decimal GetTotalOwedToMe()
        {
            return GetOutstandingByType("Owed to Me");
        }

        /// <summary>
        /// Net Debt Position = Owed to Me - I Owe.
        /// Positive means others owe you more than you owe.
        /// </summary>
        public decimal GetNetDebtPosition()
        {
            return GetTotalOwedToMe() - GetTotalDebtOutstanding();
        }

        // ── Private helper: sum (OriginalAmount - AmountPaid) for a given type ─
        private decimal GetOutstandingByType(string type)
        {
            using (SQLiteConnection conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // SUM outstanding only for debts that are not fully paid
                string sql = @"
                    SELECT COALESCE(SUM(OriginalAmount - AmountPaid), 0)
                    FROM Debts
                    WHERE Type = @Type
                      AND (OriginalAmount - AmountPaid) > 0;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Type", type);
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value) return 0m;
                    return Convert.ToDecimal(result);
                }
            }
        }
    }
}
