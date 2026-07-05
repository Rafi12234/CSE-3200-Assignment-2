// Form1.cs
// Main form of the Personal Finance Tracker application (Assignment 1 + Assignment 2).
// Assignment 1: Finance tab — income/expense tracking in memory.
// Assignment 2: Debt Tracker tab — debt management with SQLite database.
//
// Compatible with: .NET Framework 4.8 + Visual Studio 2019/2022
// ─────────────────────────────────────────────────────────────────────────

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTracker
{
    public partial class Form1 : Form
    {
        // ═════════════════════════════════════════════════════════════
        //  ASSIGNMENT 1 — IN-MEMORY STORAGE
        // ═════════════════════════════════════════════════════════════
        private List<Transaction> transactions = new List<Transaction>();

        // Assignment 1 — UI control references
        private Label          lblIncomeAmount  = new Label();
        private Label          lblExpenseAmount = new Label();
        private Label          lblBalanceAmount = new Label();
        private TextBox        txtAmount        = new TextBox();
        private ComboBox       cboCategory      = new ComboBox();
        private RadioButton    rbIncome         = new RadioButton();
        private RadioButton    rbExpense        = new RadioButton();
        private DateTimePicker dtpDate          = new DateTimePicker();
        private TextBox        txtNotes         = new TextBox();
        private DataGridView   dgvTransactions  = new DataGridView();

        // ═════════════════════════════════════════════════════════════
        //  ASSIGNMENT 2 — DEBT TRACKER
        // ═════════════════════════════════════════════════════════════
        private DebtRepository _debtRepository;

        // Assignment 2 — Debt input controls
        private TextBox        txtDebtName      = new TextBox();
        private TextBox        txtDebtAmount    = new TextBox();
        private TextBox        txtInterestRate  = new TextBox();
        private DateTimePicker dtpDebtDueDate   = new DateTimePicker();
        private ComboBox       cmbDebtType      = new ComboBox();

        // Assignment 2 — Debt grid
        private DataGridView   dgvDebts         = new DataGridView();

        // Assignment 2 — Buttons
        private Button         btnMakePayment   = new Button();
        private Button         btnDeleteDebt    = new Button();

        // Assignment 2 — Summary labels
        private Label          lblTotalOwed     = new Label();
        private Label          lblTotalOwedToMe = new Label();
        private Label          lblNetPosition   = new Label();

        // ─────────────────────────────────────────────────────────────
        //  CONSTRUCTOR
        // ─────────────────────────────────────────────────────────────
        public Form1()
        {
            this.Text            = "Personal Finance Tracker";
            this.Size            = new Size(900, 650);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.FromArgb(240, 242, 245);
            this.Font            = new Font("Segoe UI", 9f);

            // Initialize Assignment 2 database
            _debtRepository = new DebtRepository();
            _debtRepository.InitializeDatabase();

            // Build UI
            InitializeCustomComponents();

            // Load debts from database on startup
            LoadDebts();
        }

        // ═════════════════════════════════════════════════════════════
        //  MAIN UI BUILDER
        // ═════════════════════════════════════════════════════════════
        private void InitializeCustomComponents()
        {
            // ── Header ────────────────────────────────────────────────
            Panel pnlHeader = new Panel();
            pnlHeader.Location  = new Point(0, 0);
            pnlHeader.Size      = new Size(900, 50);
            pnlHeader.BackColor = Color.FromArgb(30, 55, 100);

            Label lblTitle = new Label();
            lblTitle.Text      = "  Personal Finance Tracker";
            lblTitle.Font      = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize  = false;
            lblTitle.Location  = new Point(12, 10);
            lblTitle.Size      = new Size(500, 30);
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // ── TabControl ────────────────────────────────────────────
            TabControl tabMain = new TabControl();
            tabMain.Location  = new Point(10, 58);
            tabMain.Size      = new Size(874, 552);
            tabMain.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            this.Controls.Add(tabMain);

            // ── Tab 1: Finance (Assignment 1) ─────────────────────────
            TabPage tabFinance = new TabPage("  Finance  ");
            tabFinance.BackColor = Color.FromArgb(240, 242, 245);
            tabMain.TabPages.Add(tabFinance);
            BuildFinanceTab(tabFinance);

            // ── Tab 2: Debt Tracker (Assignment 2) ────────────────────
            TabPage tabDebt = new TabPage("  Debt Tracker  ");
            tabDebt.BackColor = Color.FromArgb(240, 242, 245);
            tabMain.TabPages.Add(tabDebt);
            InitializeDebtTrackerTab(tabDebt);
        }

        // ═════════════════════════════════════════════════════════════
        //  ASSIGNMENT 1 — FINANCE TAB
        // ═════════════════════════════════════════════════════════════
        private void BuildFinanceTab(TabPage tab)
        {
            BuildSummaryCards(tab);
            BuildInputPanel(tab);
            BuildGridPanel(tab);
        }

        private void BuildSummaryCards(TabPage tab)
        {
            Panel pnlCards = new Panel();
            pnlCards.Location  = new Point(6, 8);
            pnlCards.Size      = new Size(856, 88);
            pnlCards.BackColor = Color.Transparent;

            int cardW = 274;
            int gap   = 17;

            Panel cardIncome  = CreateCard("Total Income",    Color.FromArgb(39, 174, 96),   out lblIncomeAmount);
            Panel cardExpense = CreateCard("Total Expenses",  Color.FromArgb(192, 57, 43),   out lblExpenseAmount);
            Panel cardBalance = CreateCard("Net Balance",     Color.FromArgb(41, 128, 185),  out lblBalanceAmount);

            cardIncome.Location  = new Point(0, 0);
            cardExpense.Location = new Point(cardW + gap, 0);
            cardBalance.Location = new Point((cardW + gap) * 2, 0);

            pnlCards.Controls.Add(cardIncome);
            pnlCards.Controls.Add(cardExpense);
            pnlCards.Controls.Add(cardBalance);
            tab.Controls.Add(pnlCards);

            UpdateSummary();
        }

        private Panel CreateCard(string title, Color bgColor, out Label amountLabel)
        {
            Panel card = new Panel();
            card.Size      = new Size(274, 84);
            card.BackColor = bgColor;

            Label lblT = new Label();
            lblT.Text      = title;
            lblT.Font      = new Font("Segoe UI", 9f);
            lblT.ForeColor = Color.FromArgb(210, 235, 255);
            lblT.AutoSize  = false;
            lblT.Location  = new Point(14, 10);
            lblT.Size      = new Size(246, 18);

            amountLabel = new Label();
            amountLabel.Text      = FormatCurrency(0);
            amountLabel.Font      = new Font("Segoe UI", 17f, FontStyle.Bold);
            amountLabel.ForeColor = Color.White;
            amountLabel.AutoSize  = false;
            amountLabel.Location  = new Point(14, 32);
            amountLabel.Size      = new Size(246, 40);

            card.Controls.Add(lblT);
            card.Controls.Add(amountLabel);
            return card;
        }

        private void BuildInputPanel(TabPage tab)
        {
            Panel pnlInput = new Panel();
            pnlInput.Location    = new Point(6, 104);
            pnlInput.Size        = new Size(268, 406);
            pnlInput.BackColor   = Color.White;
            pnlInput.BorderStyle = BorderStyle.FixedSingle;

            Label lbl = new Label();
            lbl.Text      = "Add Transaction";
            lbl.Font      = new Font("Segoe UI", 11f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 55, 100);
            lbl.AutoSize  = false;
            lbl.Location  = new Point(12, 12);
            lbl.Size      = new Size(240, 24);
            pnlInput.Controls.Add(lbl);

            Panel div = new Panel();
            div.Location  = new Point(12, 38);
            div.Size      = new Size(236, 2);
            div.BackColor = Color.FromArgb(220, 225, 235);
            pnlInput.Controls.Add(div);

            int y = 48, lH = 16, cH = 26, g = 5, rg = 10;

            pnlInput.Controls.Add(F1MakeLabel("Amount (in ৳)", 12, y)); y += lH + g;
            txtAmount.Location    = new Point(12, y);
            txtAmount.Size        = new Size(240, cH);
            txtAmount.Font        = new Font("Segoe UI", 10f);
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            pnlInput.Controls.Add(txtAmount); y += cH + rg;

            pnlInput.Controls.Add(F1MakeLabel("Transaction Type", 12, y)); y += lH + g;
            rbIncome.Text = "Income"; rbIncome.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            rbIncome.Location = new Point(12, y); rbIncome.Size = new Size(88, 22);
            rbIncome.Checked = true; rbIncome.ForeColor = Color.FromArgb(39, 174, 96);
            rbExpense.Text = "Expense"; rbExpense.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            rbExpense.Location = new Point(108, y); rbExpense.Size = new Size(88, 22);
            rbExpense.ForeColor = Color.FromArgb(192, 57, 43);
            pnlInput.Controls.Add(rbIncome); pnlInput.Controls.Add(rbExpense); y += 22 + rg;

            pnlInput.Controls.Add(F1MakeLabel("Category", 12, y)); y += lH + g;
            cboCategory.Location = new Point(12, y); cboCategory.Size = new Size(240, cH);
            cboCategory.Font = new Font("Segoe UI", 10f);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Items.AddRange(new string[] { "Salary", "Freelance", "Food", "Transport", "Utilities", "Other" });
            cboCategory.SelectedIndex = 0;
            pnlInput.Controls.Add(cboCategory); y += cH + rg;

            pnlInput.Controls.Add(F1MakeLabel("Date", 12, y)); y += lH + g;
            dtpDate.Location = new Point(12, y); dtpDate.Size = new Size(240, cH);
            dtpDate.Font = new Font("Segoe UI", 10f); dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Value = DateTime.Today;
            pnlInput.Controls.Add(dtpDate); y += cH + rg;

            pnlInput.Controls.Add(F1MakeLabel("Notes (optional)", 12, y)); y += lH + g;
            txtNotes.Location = new Point(12, y); txtNotes.Size = new Size(240, 54);
            txtNotes.Font = new Font("Segoe UI", 9.5f); txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Multiline = true;
            pnlInput.Controls.Add(txtNotes); y += 54 + rg + 2;

            Button btnAdd = new Button();
            btnAdd.Text = "+  Add Transaction"; btnAdd.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnAdd.Location = new Point(12, y); btnAdd.Size = new Size(240, 36);
            btnAdd.BackColor = Color.FromArgb(30, 55, 150); btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) => AddTransaction();
            btnAdd.MouseEnter += (s, e) => { btnAdd.BackColor = Color.FromArgb(50, 80, 180); };
            btnAdd.MouseLeave += (s, e) => { btnAdd.BackColor = Color.FromArgb(30, 55, 150); };
            pnlInput.Controls.Add(btnAdd);

            tab.Controls.Add(pnlInput);
        }

        private void BuildGridPanel(TabPage tab)
        {
            Panel pnlGrid = new Panel();
            pnlGrid.Location    = new Point(282, 104);
            pnlGrid.Size        = new Size(580, 406);
            pnlGrid.BackColor   = Color.White;
            pnlGrid.BorderStyle = BorderStyle.FixedSingle;

            Label lbl = new Label();
            lbl.Text = "Transaction History"; lbl.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(30, 55, 100); lbl.AutoSize = false;
            lbl.Location = new Point(12, 12); lbl.Size = new Size(400, 24);
            pnlGrid.Controls.Add(lbl);

            Panel div = new Panel();
            div.Location = new Point(12, 38); div.Size = new Size(548, 2);
            div.BackColor = Color.FromArgb(220, 225, 235);
            pnlGrid.Controls.Add(div);

            dgvTransactions.Location              = new Point(12, 46);
            dgvTransactions.Size                  = new Size(550, 312);
            dgvTransactions.ReadOnly              = true;
            dgvTransactions.AllowUserToAddRows    = false;
            dgvTransactions.AllowUserToDeleteRows = false;
            dgvTransactions.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.MultiSelect           = false;
            dgvTransactions.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.BorderStyle           = BorderStyle.None;
            dgvTransactions.BackgroundColor       = Color.White;
            dgvTransactions.GridColor             = Color.FromArgb(220, 225, 235);
            dgvTransactions.RowHeadersVisible     = false;
            dgvTransactions.Font                  = new Font("Segoe UI", 9.5f);
            dgvTransactions.CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransactions.ColumnHeadersHeight   = 36;
            dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 55, 100);
            dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTransactions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvTransactions.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTransactions.EnableHeadersVisualStyles = false;
            dgvTransactions.RowsDefaultCellStyle.BackColor = Color.White;
            dgvTransactions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 251);
            dgvTransactions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(173, 214, 240);
            dgvTransactions.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dgvTransactions.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvTransactions.RowTemplate.Height = 30;

            dgvTransactions.Columns.Add(CreateColumn("Date",     "Date",     18));
            dgvTransactions.Columns.Add(CreateColumn("Type",     "Type",     15));
            dgvTransactions.Columns.Add(CreateColumn("Category", "Category", 20));
            dgvTransactions.Columns.Add(CreateColumn("Amount",   "Amount",   22));
            dgvTransactions.Columns.Add(CreateColumn("Notes",    "Notes",    25));

            dgvTransactions.Columns["Date"].DefaultCellStyle.Alignment     = DataGridViewContentAlignment.MiddleCenter;
            dgvTransactions.Columns["Type"].DefaultCellStyle.Alignment     = DataGridViewContentAlignment.MiddleCenter;
            dgvTransactions.Columns["Category"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTransactions.Columns["Amount"].DefaultCellStyle.Alignment   = DataGridViewContentAlignment.MiddleRight;
            dgvTransactions.CellFormatting += DgvTransactions_CellFormatting;

            pnlGrid.Controls.Add(dgvTransactions);

            Button btnDelete = new Button();
            btnDelete.Text = "   Delete Selected Transaction";
            btnDelete.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnDelete.Location = new Point(12, 366); btnDelete.Size = new Size(550, 36);
            btnDelete.BackColor = Color.FromArgb(192, 57, 43); btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += (s, e) => DeleteSelectedTransaction();
            btnDelete.MouseEnter += (s, e) => { btnDelete.BackColor = Color.FromArgb(220, 75, 55); };
            btnDelete.MouseLeave += (s, e) => { btnDelete.BackColor = Color.FromArgb(192, 57, 43); };
            pnlGrid.Controls.Add(btnDelete);

            tab.Controls.Add(pnlGrid);
        }

        // ─────────────────────────────────────────────────────────────
        //  ASSIGNMENT 1 — BUSINESS LOGIC
        // ─────────────────────────────────────────────────────────────
        private void AddTransaction()
        {
            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please enter an amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus(); return;
            }
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount))
            {
                MessageBox.Show("Please enter a valid positive amount.\n\nExample: 5000 or 1500.50", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus(); return;
            }
            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus(); return;
            }

            Transaction t = new Transaction();
            t.Date     = dtpDate.Value.Date;
            t.Type     = rbIncome.Checked ? "Income" : "Expense";
            t.Category = cboCategory.SelectedItem != null ? cboCategory.SelectedItem.ToString() : "Other";
            t.Amount   = amount;
            t.Notes    = txtNotes.Text.Trim();

            transactions.Add(t);
            RefreshTransactionGrid();
            UpdateSummary();
            ClearInputFields();
        }

        private void DeleteSelectedTransaction()
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            transactions.RemoveAt(dgvTransactions.SelectedRows[0].Index);
            RefreshTransactionGrid();
            UpdateSummary();
        }

        private void RefreshTransactionGrid()
        {
            dgvTransactions.Rows.Clear();
            foreach (Transaction t in transactions)
                dgvTransactions.Rows.Add(t.Date.ToString("dd/MM/yyyy"), t.Type, t.Category, FormatCurrency(t.Amount), t.Notes);
        }

        private void UpdateSummary()
        {
            decimal inc = 0m, exp = 0m;
            foreach (Transaction t in transactions)
            {
                if (t.Type == "Income")  inc += t.Amount;
                if (t.Type == "Expense") exp += t.Amount;
            }
            decimal net = inc - exp;
            lblIncomeAmount.Text  = FormatCurrency(inc);
            lblExpenseAmount.Text = FormatCurrency(exp);
            lblBalanceAmount.Text = FormatCurrency(net);
            lblBalanceAmount.ForeColor = net >= 0 ? Color.FromArgb(190, 255, 190) : Color.FromArgb(255, 160, 160);
        }

        private void ClearInputFields()
        {
            txtAmount.Text = string.Empty; txtNotes.Text = string.Empty;
            cboCategory.SelectedIndex = 0; rbIncome.Checked = true;
            dtpDate.Value = DateTime.Today; txtAmount.Focus();
        }

        private void DgvTransactions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTransactions.Columns[e.ColumnIndex].Name == "Type" && e.Value != null)
            {
                string v = e.Value.ToString();
                if (v == "Income")  { e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96);  e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); }
                if (v == "Expense") { e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43); e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); }
            }
        }

        // ═════════════════════════════════════════════════════════════
        //  ASSIGNMENT 2 — DEBT TRACKER TAB
        // ═════════════════════════════════════════════════════════════
        private void InitializeDebtTrackerTab(TabPage tab)
        {
            // ── Left panel: Add Debt ──────────────────────────────────
            Panel pnlAddDebt = new Panel();
            pnlAddDebt.Location    = new Point(6, 8);
            pnlAddDebt.Size        = new Size(268, 430);
            pnlAddDebt.BackColor   = Color.White;
            pnlAddDebt.BorderStyle = BorderStyle.FixedSingle;
            tab.Controls.Add(pnlAddDebt);

            // Panel heading
            Label lblHead = new Label();
            lblHead.Text = "Add Debt Record"; lblHead.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblHead.ForeColor = Color.FromArgb(80, 40, 140); lblHead.AutoSize = false;
            lblHead.Location = new Point(12, 12); lblHead.Size = new Size(240, 24);
            pnlAddDebt.Controls.Add(lblHead);

            Panel div0 = new Panel();
            div0.Location = new Point(12, 38); div0.Size = new Size(236, 2);
            div0.BackColor = Color.FromArgb(220, 225, 235);
            pnlAddDebt.Controls.Add(div0);

            int y = 48, lH = 16, cH = 26, g = 5, rg = 10;

            // Creditor/Debtor Name
            pnlAddDebt.Controls.Add(D2MakeLabel("Creditor / Debtor Name", 12, y)); y += lH + g;
            txtDebtName.Location = new Point(12, y); txtDebtName.Size = new Size(240, cH);
            txtDebtName.Font = new Font("Segoe UI", 10f); txtDebtName.BorderStyle = BorderStyle.FixedSingle;
            pnlAddDebt.Controls.Add(txtDebtName); y += cH + rg;

            // Total Debt Amount
            pnlAddDebt.Controls.Add(D2MakeLabel("Total Debt Amount (৳)", 12, y)); y += lH + g;
            txtDebtAmount.Location = new Point(12, y); txtDebtAmount.Size = new Size(240, cH);
            txtDebtAmount.Font = new Font("Segoe UI", 10f); txtDebtAmount.BorderStyle = BorderStyle.FixedSingle;
            pnlAddDebt.Controls.Add(txtDebtAmount); y += cH + rg;

            // Interest Rate
            pnlAddDebt.Controls.Add(D2MakeLabel("Interest Rate (%)", 12, y)); y += lH + g;
            txtInterestRate.Location = new Point(12, y); txtInterestRate.Size = new Size(240, cH);
            txtInterestRate.Font = new Font("Segoe UI", 10f); txtInterestRate.BorderStyle = BorderStyle.FixedSingle;
            txtInterestRate.Text = "0";
            pnlAddDebt.Controls.Add(txtInterestRate); y += cH + rg;

            // Due Date
            pnlAddDebt.Controls.Add(D2MakeLabel("Due Date", 12, y)); y += lH + g;
            dtpDebtDueDate.Location = new Point(12, y); dtpDebtDueDate.Size = new Size(240, cH);
            dtpDebtDueDate.Font = new Font("Segoe UI", 10f); dtpDebtDueDate.Format = DateTimePickerFormat.Short;
            dtpDebtDueDate.Value = DateTime.Today;
            pnlAddDebt.Controls.Add(dtpDebtDueDate); y += cH + rg;

            // Debt Type
            pnlAddDebt.Controls.Add(D2MakeLabel("Debt Type", 12, y)); y += lH + g;
            cmbDebtType.Location = new Point(12, y); cmbDebtType.Size = new Size(240, cH);
            cmbDebtType.Font = new Font("Segoe UI", 10f);
            cmbDebtType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDebtType.Items.AddRange(new string[] { "I Owe", "Owed to Me" });
            cmbDebtType.SelectedIndex = 0;
            pnlAddDebt.Controls.Add(cmbDebtType); y += cH + rg + 4;

            // Add Debt button
            Button btnAddDebt = new Button();
            btnAddDebt.Text = "+ Add Debt"; btnAddDebt.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnAddDebt.Location = new Point(12, y); btnAddDebt.Size = new Size(240, 36);
            btnAddDebt.BackColor = Color.FromArgb(80, 40, 140); btnAddDebt.ForeColor = Color.White;
            btnAddDebt.FlatStyle = FlatStyle.Flat; btnAddDebt.Cursor = Cursors.Hand;
            btnAddDebt.FlatAppearance.BorderSize = 0;
            btnAddDebt.Click += (s, e) => AddDebt();
            btnAddDebt.MouseEnter += (s, e) => { btnAddDebt.BackColor = Color.FromArgb(100, 55, 170); };
            btnAddDebt.MouseLeave += (s, e) => { btnAddDebt.BackColor = Color.FromArgb(80, 40, 140);  };
            pnlAddDebt.Controls.Add(btnAddDebt);

            // ── Right panel: Debt Grid ────────────────────────────────
            Panel pnlDebtGrid = new Panel();
            pnlDebtGrid.Location    = new Point(282, 8);
            pnlDebtGrid.Size        = new Size(580, 430);
            pnlDebtGrid.BackColor   = Color.White;
            pnlDebtGrid.BorderStyle = BorderStyle.FixedSingle;
            tab.Controls.Add(pnlDebtGrid);

            Label lblGridHead = new Label();
            lblGridHead.Text = "Debt Records"; lblGridHead.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblGridHead.ForeColor = Color.FromArgb(80, 40, 140); lblGridHead.AutoSize = false;
            lblGridHead.Location = new Point(12, 12); lblGridHead.Size = new Size(400, 24);
            pnlDebtGrid.Controls.Add(lblGridHead);

            Panel div1 = new Panel();
            div1.Location = new Point(12, 38); div1.Size = new Size(548, 2);
            div1.BackColor = Color.FromArgb(220, 225, 235);
            pnlDebtGrid.Controls.Add(div1);

            // DataGridView setup
            dgvDebts.Location              = new Point(12, 46);
            dgvDebts.Size                  = new Size(550, 310);
            dgvDebts.ReadOnly              = true;
            dgvDebts.AllowUserToAddRows    = false;
            dgvDebts.AllowUserToDeleteRows = false;
            dgvDebts.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgvDebts.MultiSelect           = false;
            dgvDebts.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDebts.BorderStyle           = BorderStyle.None;
            dgvDebts.BackgroundColor       = Color.White;
            dgvDebts.GridColor             = Color.FromArgb(220, 225, 235);
            dgvDebts.RowHeadersVisible     = false;
            dgvDebts.Font                  = new Font("Segoe UI", 9f);
            dgvDebts.CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDebts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDebts.ColumnHeadersHeight   = 36;
            dgvDebts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(80, 40, 140);
            dgvDebts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDebts.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvDebts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDebts.EnableHeadersVisualStyles = false;
            dgvDebts.RowsDefaultCellStyle.BackColor = Color.White;
            dgvDebts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 245, 255);
            dgvDebts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 180, 240);
            dgvDebts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dgvDebts.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvDebts.RowTemplate.Height = 30;

            // Hidden column for Debt Id
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "DebtId"; colId.Visible = false;
            dgvDebts.Columns.Add(colId);

            dgvDebts.Columns.Add(CreateColumn("DebtName",       "Name",            20));
            dgvDebts.Columns.Add(CreateColumn("DebtType",       "Type",            14));
            dgvDebts.Columns.Add(CreateColumn("OriginalAmt",    "Original Amount", 18));
            dgvDebts.Columns.Add(CreateColumn("AmtPaid",        "Amount Paid",     16));
            dgvDebts.Columns.Add(CreateColumn("Outstanding",    "Outstanding",     18));
            dgvDebts.Columns.Add(CreateColumn("DueDateCol",     "Due Date",        14));
            dgvDebts.Columns.Add(CreateColumn("StatusCol",      "Status",          10));

            dgvDebts.Columns["OriginalAmt"].DefaultCellStyle.Alignment  = DataGridViewContentAlignment.MiddleRight;
            dgvDebts.Columns["AmtPaid"].DefaultCellStyle.Alignment      = DataGridViewContentAlignment.MiddleRight;
            dgvDebts.Columns["Outstanding"].DefaultCellStyle.Alignment  = DataGridViewContentAlignment.MiddleRight;
            dgvDebts.Columns["DueDateCol"].DefaultCellStyle.Alignment   = DataGridViewContentAlignment.MiddleCenter;
            dgvDebts.Columns["StatusCol"].DefaultCellStyle.Alignment    = DataGridViewContentAlignment.MiddleCenter;
            dgvDebts.Columns["DebtType"].DefaultCellStyle.Alignment     = DataGridViewContentAlignment.MiddleCenter;

            // Row color highlighting by status
            dgvDebts.RowPrePaint += DgvDebts_RowPrePaint;

            pnlDebtGrid.Controls.Add(dgvDebts);

            // Action buttons
            btnMakePayment.Text = "Make Payment"; btnMakePayment.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnMakePayment.Location = new Point(12, 364); btnMakePayment.Size = new Size(186, 34);
            btnMakePayment.BackColor = Color.FromArgb(39, 174, 96); btnMakePayment.ForeColor = Color.White;
            btnMakePayment.FlatStyle = FlatStyle.Flat; btnMakePayment.Cursor = Cursors.Hand;
            btnMakePayment.FlatAppearance.BorderSize = 0;
            btnMakePayment.Click += (s, e) => OpenPaymentForm();
            btnMakePayment.MouseEnter += (s, e) => { btnMakePayment.BackColor = Color.FromArgb(50, 200, 110); };
            btnMakePayment.MouseLeave += (s, e) => { btnMakePayment.BackColor = Color.FromArgb(39, 174, 96);  };
            pnlDebtGrid.Controls.Add(btnMakePayment);

            btnDeleteDebt.Text = "Delete Debt"; btnDeleteDebt.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnDeleteDebt.Location = new Point(208, 364); btnDeleteDebt.Size = new Size(170, 34);
            btnDeleteDebt.BackColor = Color.FromArgb(192, 57, 43); btnDeleteDebt.ForeColor = Color.White;
            btnDeleteDebt.FlatStyle = FlatStyle.Flat; btnDeleteDebt.Cursor = Cursors.Hand;
            btnDeleteDebt.FlatAppearance.BorderSize = 0;
            btnDeleteDebt.Click += (s, e) => DeleteSelectedDebt();
            btnDeleteDebt.MouseEnter += (s, e) => { btnDeleteDebt.BackColor = Color.FromArgb(220, 75, 55); };
            btnDeleteDebt.MouseLeave += (s, e) => { btnDeleteDebt.BackColor = Color.FromArgb(192, 57, 43); };
            pnlDebtGrid.Controls.Add(btnDeleteDebt);

            // ── Summary bar at bottom ─────────────────────────────────
            Panel pnlSummary = new Panel();
            pnlSummary.Location    = new Point(6, 446);
            pnlSummary.Size        = new Size(856, 68);
            pnlSummary.BackColor   = Color.White;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            tab.Controls.Add(pnlSummary);

            // Summary heading
            Label lblSumHead = new Label();
            lblSumHead.Text = "Debt Summary"; lblSumHead.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblSumHead.ForeColor = Color.FromArgb(80, 40, 140); lblSumHead.AutoSize = false;
            lblSumHead.Location = new Point(12, 8); lblSumHead.Size = new Size(150, 16);
            pnlSummary.Controls.Add(lblSumHead);

            // Total Debt Outstanding
            Label lblOwedTitle = new Label();
            lblOwedTitle.Text = "Total Debt Outstanding"; lblOwedTitle.Font = new Font("Segoe UI", 8.5f);
            lblOwedTitle.ForeColor = Color.FromArgb(100, 100, 110); lblOwedTitle.AutoSize = false;
            lblOwedTitle.Location = new Point(12, 28); lblOwedTitle.Size = new Size(170, 16);
            pnlSummary.Controls.Add(lblOwedTitle);

            lblTotalOwed.Text = FormatCurrency(0); lblTotalOwed.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblTotalOwed.ForeColor = Color.FromArgb(192, 57, 43);
            lblTotalOwed.AutoSize = false; lblTotalOwed.Location = new Point(12, 44); lblTotalOwed.Size = new Size(200, 20);
            pnlSummary.Controls.Add(lblTotalOwed);

            // Total Owed to Me
            Label lblOwedToMeTitle = new Label();
            lblOwedToMeTitle.Text = "Total Owed to Me"; lblOwedToMeTitle.Font = new Font("Segoe UI", 8.5f);
            lblOwedToMeTitle.ForeColor = Color.FromArgb(100, 100, 110); lblOwedToMeTitle.AutoSize = false;
            lblOwedToMeTitle.Location = new Point(300, 28); lblOwedToMeTitle.Size = new Size(170, 16);
            pnlSummary.Controls.Add(lblOwedToMeTitle);

            lblTotalOwedToMe.Text = FormatCurrency(0); lblTotalOwedToMe.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblTotalOwedToMe.ForeColor = Color.FromArgb(39, 174, 96);
            lblTotalOwedToMe.AutoSize = false; lblTotalOwedToMe.Location = new Point(300, 44); lblTotalOwedToMe.Size = new Size(200, 20);
            pnlSummary.Controls.Add(lblTotalOwedToMe);

            // Net Debt Position
            Label lblNetTitle = new Label();
            lblNetTitle.Text = "Net Debt Position"; lblNetTitle.Font = new Font("Segoe UI", 8.5f);
            lblNetTitle.ForeColor = Color.FromArgb(100, 100, 110); lblNetTitle.AutoSize = false;
            lblNetTitle.Location = new Point(580, 28); lblNetTitle.Size = new Size(170, 16);
            pnlSummary.Controls.Add(lblNetTitle);

            lblNetPosition.Text = FormatCurrency(0); lblNetPosition.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblNetPosition.ForeColor = Color.FromArgb(41, 128, 185);
            lblNetPosition.AutoSize = false; lblNetPosition.Location = new Point(580, 44); lblNetPosition.Size = new Size(250, 20);
            pnlSummary.Controls.Add(lblNetPosition);
        }

        // ─────────────────────────────────────────────────────────────
        //  ASSIGNMENT 2 — BUSINESS LOGIC
        // ─────────────────────────────────────────────────────────────

        /// <summary>Loads all debts from the database and populates the grid.</summary>
        private void LoadDebts()
        {
            dgvDebts.Rows.Clear();
            List<Debt> debts = _debtRepository.GetAllDebts();

            foreach (Debt d in debts)
            {
                dgvDebts.Rows.Add(
                    d.Id,
                    d.Name,
                    d.Type,
                    FormatCurrency(d.OriginalAmount),
                    FormatCurrency(d.AmountPaid),
                    FormatCurrency(d.Outstanding),
                    d.DueDate.ToString("dd/MM/yyyy"),
                    d.Status
                );
            }

            UpdateDebtSummary();
        }

        /// <summary>Validates inputs and adds a new debt to the database.</summary>
        private void AddDebt()
        {
            // Validate Name
            if (string.IsNullOrWhiteSpace(txtDebtName.Text))
            {
                MessageBox.Show("Please enter the creditor/debtor name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDebtName.Focus(); return;
            }

            // Validate Amount
            if (string.IsNullOrWhiteSpace(txtDebtAmount.Text))
            {
                MessageBox.Show("Please enter a valid debt amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDebtAmount.Focus(); return;
            }
            decimal debtAmt;
            if (!decimal.TryParse(txtDebtAmount.Text.Trim(), out debtAmt) || debtAmt <= 0)
            {
                MessageBox.Show("Please enter a valid debt amount greater than 0.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDebtAmount.Focus(); return;
            }

            // Validate Interest Rate
            if (string.IsNullOrWhiteSpace(txtInterestRate.Text))
            {
                MessageBox.Show("Please enter an interest rate (0 if none).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInterestRate.Focus(); return;
            }
            decimal rate;
            if (!decimal.TryParse(txtInterestRate.Text.Trim(), out rate) || rate < 0 || rate > 100)
            {
                MessageBox.Show("Interest rate must be between 0 and 100.", "Invalid Rate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInterestRate.Focus(); return;
            }

            // Validate Debt Type
            if (cmbDebtType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a debt type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build Debt object
            Debt debt = new Debt();
            debt.Name           = txtDebtName.Text.Trim();
            debt.Type           = cmbDebtType.SelectedItem.ToString();
            debt.OriginalAmount = debtAmt;
            debt.InterestRate   = rate;
            debt.AmountPaid     = 0;
            debt.DueDate        = dtpDebtDueDate.Value.Date;

            try
            {
                _debtRepository.AddDebt(debt);
                LoadDebts();
                ClearDebtInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save debt.\n\nDetails: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Deletes the selected debt and all its payments from the database.</summary>
        private void DeleteSelectedDebt()
        {
            if (dgvDebts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a debt record to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Are you sure you want to delete this debt record?\nAll associated payments will also be deleted.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int debtId = GetSelectedDebtId();
            if (debtId < 0) return;

            try
            {
                _debtRepository.DeleteDebt(debtId);
                LoadDebts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete debt.\n\nDetails: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Opens the DebtPaymentForm modal for the selected debt.</summary>
        private void OpenPaymentForm()
        {
            if (dgvDebts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a debt record first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int debtId = GetSelectedDebtId();
            if (debtId < 0) return;

            // Check if already paid
            Debt selected = _debtRepository.GetDebtById(debtId);
            if (selected != null && selected.Outstanding <= 0)
            {
                MessageBox.Show("This debt is already fully paid. No payment needed.", "Already Paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (DebtPaymentForm payForm = new DebtPaymentForm(_debtRepository, debtId))
            {
                if (payForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Refresh grid and summary after successful payment
                    LoadDebts();
                }
            }
        }

        /// <summary>Refreshes the three summary labels at the bottom of the Debt tab.</summary>
        private void UpdateDebtSummary()
        {
            decimal totalOwed    = _debtRepository.GetTotalDebtOutstanding();
            decimal totalOwedMe  = _debtRepository.GetTotalOwedToMe();
            decimal net          = _debtRepository.GetNetDebtPosition();

            lblTotalOwed.Text    = FormatCurrency(totalOwed);
            lblTotalOwedToMe.Text = FormatCurrency(totalOwedMe);
            lblNetPosition.Text  = FormatCurrency(net);

            // Color net position: green = positive, red = negative, blue = zero
            if (net > 0)       lblNetPosition.ForeColor = Color.FromArgb(39, 174, 96);
            else if (net < 0)  lblNetPosition.ForeColor = Color.FromArgb(192, 57, 43);
            else               lblNetPosition.ForeColor = Color.FromArgb(41, 128, 185);
        }

        /// <summary>Gets the Debt Id stored in the hidden column of the selected row.</summary>
        private int GetSelectedDebtId()
        {
            if (dgvDebts.SelectedRows.Count == 0) return -1;
            object val = dgvDebts.SelectedRows[0].Cells["DebtId"].Value;
            if (val == null) return -1;
            int id;
            if (int.TryParse(val.ToString(), out id)) return id;
            return -1;
        }

        /// <summary>Highlights Overdue rows in light red and Paid rows in light green.</summary>
        private void DgvDebts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvDebts.Rows.Count) return;
            DataGridViewRow row = dgvDebts.Rows[e.RowIndex];
            object statusVal = row.Cells["StatusCol"].Value;
            if (statusVal == null) return;

            string status = statusVal.ToString();
            if (status == "Overdue")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 30, 30);
            }
            else if (status == "Paid")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 225);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(30, 120, 50);
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            }
        }

        /// <summary>Resets all debt input fields to defaults after a successful add.</summary>
        private void ClearDebtInputFields()
        {
            txtDebtName.Text      = string.Empty;
            txtDebtAmount.Text    = string.Empty;
            txtInterestRate.Text  = "0";
            dtpDebtDueDate.Value  = DateTime.Today;
            cmbDebtType.SelectedIndex = 0;
            txtDebtName.Focus();
        }

        // ═════════════════════════════════════════════════════════════
        //  SHARED HELPERS
        // ═════════════════════════════════════════════════════════════

        /// <summary>Formats a decimal as Bangladeshi Taka. Example: 12000.50 → ৳ 12,000.50</summary>
        private string FormatCurrency(decimal amount)
        {
            return string.Format("৳ {0:N2}", amount);
        }

        /// <summary>Creates a small field label for Assignment 1 panel.</summary>
        private Label F1MakeLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text; lbl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(80, 85, 105); lbl.AutoSize = false;
            lbl.Location = new Point(x, y); lbl.Size = new Size(244, 16);
            return lbl;
        }

        /// <summary>Creates a small field label for Assignment 2 panel.</summary>
        private Label D2MakeLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text; lbl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(80, 40, 140); lbl.AutoSize = false;
            lbl.Location = new Point(x, y); lbl.Size = new Size(240, 16);
            return lbl;
        }

        /// <summary>Creates a DataGridView text column with fill weight.</summary>
        private DataGridViewTextBoxColumn CreateColumn(string name, string header, int fillWeight)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name       = name;
            col.HeaderText = header;
            col.FillWeight = fillWeight;
            col.SortMode   = DataGridViewColumnSortMode.NotSortable;
            return col;
        }
    }
}
