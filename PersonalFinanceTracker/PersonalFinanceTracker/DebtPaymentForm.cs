// DebtPaymentForm.cs
// Modal child form for recording a payment against a selected debt.
// Opened via ShowDialog() from the main form's Debt Tracker tab.
// Shows real-time outstanding preview as the user types a payment amount.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTracker
{
    /// <summary>
    /// Modal form that allows the user to make a partial or full payment
    /// against a selected debt record. Opened from Form1 via ShowDialog().
    /// </summary>
    public class DebtPaymentForm : Form
    {
        // ── Dependencies ───────────────────────────────────────────────
        private readonly DebtRepository _repository;
        private readonly int            _debtId;
        private Debt                    _debt;         // Loaded from DB in constructor

        // ── UI Controls ────────────────────────────────────────────────
        private Label          lblDebtInfo;
        private Label          lblPaymentAmountTitle;
        private TextBox        txtPaymentAmount;
        private Label          lblPaymentDateTitle;
        private DateTimePicker dtpPaymentDate;
        private Label          lblPreview;             // Real-time outstanding preview
        private Button         btnConfirmPayment;
        private Button         btnCancel;

        // ──────────────────────────────────────────────────────────────
        //  CONSTRUCTOR
        // ──────────────────────────────────────────────────────────────
        public DebtPaymentForm(DebtRepository repository, int debtId)
        {
            _repository = repository;
            _debtId     = debtId;

            // Load the debt record from DB
            _debt = _repository.GetDebtById(_debtId);

            // Build the form
            SetupForm();
            BuildControls();
        }

        // ──────────────────────────────────────────────────────────────
        //  FORM SETUP
        // ──────────────────────────────────────────────────────────────
        private void SetupForm()
        {
            this.Text            = "Make Payment";
            this.Size            = new Size(420, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.BackColor       = Color.FromArgb(240, 242, 245);
            this.Font            = new Font("Segoe UI", 9f);
        }

        // ──────────────────────────────────────────────────────────────
        //  BUILD ALL CONTROLS
        // ──────────────────────────────────────────────────────────────
        private void BuildControls()
        {
            // ── Header bar ────────────────────────────────────────────
            Panel pnlHeader = new Panel();
            pnlHeader.Location  = new Point(0, 0);
            pnlHeader.Size      = new Size(420, 44);
            pnlHeader.BackColor = Color.FromArgb(80, 40, 140); // Purple

            Label lblTitle = new Label();
            lblTitle.Text      = "  Make Payment";
            lblTitle.Font      = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize  = false;
            lblTitle.Location  = new Point(10, 10);
            lblTitle.Size      = new Size(380, 24);
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // ── White content panel ───────────────────────────────────
            Panel pnlContent = new Panel();
            pnlContent.Location    = new Point(10, 54);
            pnlContent.Size        = new Size(384, 210);
            pnlContent.BackColor   = Color.White;
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(pnlContent);

            int y = 14;

            // ── Debt info label ───────────────────────────────────────
            lblDebtInfo = new Label();
            lblDebtInfo.Location  = new Point(12, y);
            lblDebtInfo.Size      = new Size(356, 20);
            lblDebtInfo.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblDebtInfo.ForeColor = Color.FromArgb(80, 40, 140);

            // Format: "Rahim Bhai — Outstanding: ৳ 40,000.00"
            if (_debt != null)
                lblDebtInfo.Text = _debt.Name + "  —  Outstanding: " + FormatCurrency(_debt.Outstanding);
            else
                lblDebtInfo.Text = "Debt not found.";

            pnlContent.Controls.Add(lblDebtInfo);
            y += 28;

            // ── Thin divider ──────────────────────────────────────────
            Panel div = new Panel();
            div.Location  = new Point(12, y);
            div.Size      = new Size(356, 1);
            div.BackColor = Color.FromArgb(220, 225, 235);
            pnlContent.Controls.Add(div);
            y += 10;

            // ── Payment Amount ────────────────────────────────────────
            lblPaymentAmountTitle = MakeLabel("Payment Amount (৳)", 12, y);
            pnlContent.Controls.Add(lblPaymentAmountTitle);
            y += 18;

            txtPaymentAmount = new TextBox();
            txtPaymentAmount.Location    = new Point(12, y);
            txtPaymentAmount.Size        = new Size(356, 26);
            txtPaymentAmount.Font        = new Font("Segoe UI", 10f);
            txtPaymentAmount.BorderStyle = BorderStyle.FixedSingle;
            // Wire up real-time preview
            txtPaymentAmount.TextChanged += TxtPaymentAmount_TextChanged;
            pnlContent.Controls.Add(txtPaymentAmount);
            y += 32;

            // ── Payment Date ──────────────────────────────────────────
            lblPaymentDateTitle = MakeLabel("Payment Date", 12, y);
            pnlContent.Controls.Add(lblPaymentDateTitle);
            y += 18;

            dtpPaymentDate = new DateTimePicker();
            dtpPaymentDate.Location = new Point(12, y);
            dtpPaymentDate.Size     = new Size(356, 26);
            dtpPaymentDate.Font     = new Font("Segoe UI", 10f);
            dtpPaymentDate.Format   = DateTimePickerFormat.Short;
            dtpPaymentDate.Value    = DateTime.Today;
            pnlContent.Controls.Add(dtpPaymentDate);
            y += 34;

            // ── Real-time preview label ───────────────────────────────
            lblPreview = new Label();
            lblPreview.Location  = new Point(12, y);
            lblPreview.Size      = new Size(356, 20);
            lblPreview.Font      = new Font("Segoe UI", 9f, FontStyle.Italic);
            lblPreview.ForeColor = Color.FromArgb(80, 40, 140);
            lblPreview.Text      = _debt != null
                ? "After payment: Outstanding = " + FormatCurrency(_debt.Outstanding)
                : "";
            pnlContent.Controls.Add(lblPreview);

            // ── Buttons ───────────────────────────────────────────────
            btnConfirmPayment = new Button();
            btnConfirmPayment.Text      = "Confirm Payment";
            btnConfirmPayment.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnConfirmPayment.Location  = new Point(10, 272);
            btnConfirmPayment.Size      = new Size(185, 36);
            btnConfirmPayment.BackColor = Color.FromArgb(80, 40, 140);
            btnConfirmPayment.ForeColor = Color.White;
            btnConfirmPayment.FlatStyle = FlatStyle.Flat;
            btnConfirmPayment.Cursor    = Cursors.Hand;
            btnConfirmPayment.FlatAppearance.BorderSize = 0;
            btnConfirmPayment.Click += BtnConfirmPayment_Click;
            // Hover effect
            btnConfirmPayment.MouseEnter += (s, e) => { btnConfirmPayment.BackColor = Color.FromArgb(100, 55, 170); };
            btnConfirmPayment.MouseLeave += (s, e) => { btnConfirmPayment.BackColor = Color.FromArgb(80, 40, 140);  };
            this.Controls.Add(btnConfirmPayment);

            btnCancel = new Button();
            btnCancel.Text      = "Cancel";
            btnCancel.Font      = new Font("Segoe UI", 10f);
            btnCancel.Location  = new Point(205, 272);
            btnCancel.Size      = new Size(185, 36);
            btnCancel.BackColor = Color.FromArgb(150, 155, 165);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor    = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnCancel.MouseEnter += (s, e) => { btnCancel.BackColor = Color.FromArgb(120, 125, 135); };
            btnCancel.MouseLeave += (s, e) => { btnCancel.BackColor = Color.FromArgb(150, 155, 165); };
            this.Controls.Add(btnCancel);
        }

        // ──────────────────────────────────────────────────────────────
        //  REAL-TIME PREVIEW — fires every time the user types
        // ──────────────────────────────────────────────────────────────
        private void TxtPaymentAmount_TextChanged(object sender, EventArgs e)
        {
            if (_debt == null) return;

            decimal payAmt;
            if (decimal.TryParse(txtPaymentAmount.Text.Trim(), out payAmt) && payAmt > 0)
            {
                decimal remaining = _debt.Outstanding - payAmt;
                if (remaining < 0) remaining = 0;
                lblPreview.Text      = "After payment: Outstanding = " + FormatCurrency(remaining);
                lblPreview.ForeColor = remaining <= 0
                    ? Color.FromArgb(39, 174, 96)   // Green — fully paid
                    : Color.FromArgb(80, 40, 140);   // Purple — still outstanding
            }
            else
            {
                // Nothing typed yet or invalid — show current outstanding
                lblPreview.Text      = "After payment: Outstanding = " + FormatCurrency(_debt.Outstanding);
                lblPreview.ForeColor = Color.FromArgb(80, 40, 140);
            }
        }

        // ──────────────────────────────────────────────────────────────
        //  CONFIRM PAYMENT BUTTON
        // ──────────────────────────────────────────────────────────────
        private void BtnConfirmPayment_Click(object sender, EventArgs e)
        {
            // ── Guard: debt must exist ─────────────────────────────────
            if (_debt == null)
            {
                MessageBox.Show("Debt record not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ── Guard: already paid ────────────────────────────────────
            if (_debt.Outstanding <= 0)
            {
                MessageBox.Show("This debt is already fully paid.", "Already Paid",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ── Validate: not empty ────────────────────────────────────
            if (string.IsNullOrWhiteSpace(txtPaymentAmount.Text))
            {
                MessageBox.Show("Please enter a payment amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            // ── Validate: valid decimal ────────────────────────────────
            decimal payAmt;
            if (!decimal.TryParse(txtPaymentAmount.Text.Trim(), out payAmt))
            {
                MessageBox.Show("Please enter a valid payment amount.\n\nExample: 5000 or 2500.50",
                    "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            // ── Validate: greater than zero ────────────────────────────
            if (payAmt <= 0)
            {
                MessageBox.Show("Payment amount must be greater than 0.",
                    "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            // ── Validate: cannot exceed outstanding ────────────────────
            if (payAmt > _debt.Outstanding)
            {
                MessageBox.Show(
                    "Payment amount cannot exceed the outstanding balance.\n\nCurrent outstanding: " + FormatCurrency(_debt.Outstanding),
                    "Amount Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            // ── All valid: create and save the payment ─────────────────
            DebtPayment payment = new DebtPayment();
            payment.DebtId        = _debtId;
            payment.PaymentAmount = payAmt;
            payment.PaymentDate   = dtpPaymentDate.Value.Date;

            try
            {
                _repository.AddPayment(payment);

                // Success — close with OK so the main form knows to refresh
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save payment.\n\nDetails: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────
        //  HELPERS
        // ──────────────────────────────────────────────────────────────
        private string FormatCurrency(decimal amount)
        {
            return string.Format("৳ {0:N2}", amount);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text      = text;
            lbl.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(80, 85, 105);
            lbl.AutoSize  = false;
            lbl.Location  = new Point(x, y);
            lbl.Size      = new Size(356, 16);
            return lbl;
        }
    }
}
