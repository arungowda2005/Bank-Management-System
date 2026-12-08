using BankingBusiness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;

using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmHistoryTransaction : Form
    {
        private readonly clsBankTransaction _bankTransactionService =
    new clsBankTransaction(new BankTransactionDataAdapter());
        private DataTable _dtTransaction;
        private DataView _transactionView;

        private int _currentPage = 1;
        private const int PageSize = 10;



        public frmHistoryTransaction()
        {
            InitializeComponent();
            ApplyTransactionHistoryDesign();

        }


        private void DgvTransaction_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                if (dgvTransactions.Columns.Count < 9)
                {
                    MessageBox.Show($"Expected 9 columns, but found {dgvTransactions.Columns.Count}");
                    return;
                }

                // Set proper column names
                dgvTransactions.Columns["TransactionID"].HeaderText = "Transaction ID";
                dgvTransactions.Columns["TransactionID"].Width = 80;

                dgvTransactions.Columns["TypeName"].HeaderText = "Type";
                dgvTransactions.Columns["TypeName"].Width = 80;

                dgvTransactions.Columns["Amount"].HeaderText = "Amount";
                dgvTransactions.Columns["Amount"].Width = 80;
                dgvTransactions.Columns["Amount"].DefaultCellStyle.Format = "C2";

                dgvTransactions.Columns["BalanceAfter"].HeaderText = "Balance";
                dgvTransactions.Columns["BalanceAfter"].Width = 80;
                dgvTransactions.Columns["BalanceAfter"].DefaultCellStyle.Format = "C2";

                dgvTransactions.Columns["TransactionDate"].HeaderText = "Date";
                dgvTransactions.Columns["TransactionDate"].Width = 120;
                dgvTransactions.Columns["TransactionDate"].DefaultCellStyle.Format = "g";

                dgvTransactions.Columns["Description"].HeaderText = "Description";
                dgvTransactions.Columns["Description"].Width = 150;

                dgvTransactions.Columns["FromAccount"].HeaderText = "From Account";
                dgvTransactions.Columns["FromAccount"].Width = 100;

                dgvTransactions.Columns["ToAccount"].HeaderText = "To Account";
                dgvTransactions.Columns["ToAccount"].Width = 100;

                dgvTransactions.Columns["UserID"].HeaderText = "User ID";
                dgvTransactions.Columns["UserID"].Width = 60;



            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error configuring grid columns: {ex.Message}");
            }
        }
        private string EscapeRowFilterValue(string value)
        {
            return value.Replace("'", "''")
                        .Replace("[", "[[]")
                        .Replace("%", "[%]")
                        .Replace("*", "[*]");
        }
        private void ApplyTransactionFilters()
        {
            if (_transactionView == null)
                return;

            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show(
                    "From Date cannot be later than To Date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            List<string> filters = new List<string>();

            // Account number filter: match sender OR recipient.
            string accountNumber = txtAccountNumber.Text.Trim();

            if (!string.IsNullOrWhiteSpace(accountNumber))
            {
                string account = EscapeRowFilterValue(accountNumber);

                filters.Add(
                    $"(FromAccount LIKE '%{account}%' OR ToAccount LIKE '%{account}%')");
            }

            // Transaction type filter
            if (cmbTransactionType.SelectedIndex > 0)
            {
                string type = EscapeRowFilterValue(
                    cmbTransactionType.Text.Trim());

                filters.Add($"TypeName = '{type}'");
            }



            // Date filter: inclusive of the entire To Date
            filters.Add(
                $"TransactionDate >= #{fromDate:MM/dd/yyyy}#");

            filters.Add(
                $"TransactionDate < #{toDate.AddDays(1):MM/dd/yyyy}#");

            _transactionView.RowFilter = string.Join(" AND ", filters);

            _currentPage = 1;

            LoadTransactionPage();
        }
        private void LoadTransactions()
        {
            try
            {
                _dtTransaction = _bankTransactionService.GetAllBankTransaction();

                if (_dtTransaction == null)
                    throw new InvalidOperationException(
                        "Unable to retrieve transaction data.");

                _transactionView = _dtTransaction.DefaultView;

                _currentPage = 1;

                ApplyTransactionFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading transactions: " + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void LoadTransactionTypes()
        {
            cmbTransactionType.Items.Clear();

            cmbTransactionType.Items.Add("All Transactions");
            cmbTransactionType.Items.Add("Deposit");
            cmbTransactionType.Items.Add("Withdraw");
            cmbTransactionType.Items.Add("Transfer");
            cmbTransactionType.Items.Add("TransferIn");

            cmbTransactionType.SelectedIndex = 0;
        }
        private void frmHistoryTransaction_Load(object sender, EventArgs e)
        {
            // Permission check removed - allow all

            // Set the default date range
            dtpFromDate.Value = DateTime.Today.AddYears(-10);
            dtpToDate.Value = DateTime.Today;

            LoadTransactionTypes();
            LoadTransactions();
        }
        private void UpdateTransactionStatistics()
        {
            if (_transactionView == null)
                return;

            int totalTransactions = _transactionView.Count;

            decimal totalDeposits = 0m;
            decimal totalWithdrawals = 0m;
            decimal netAmount = 0m;

            foreach (DataRowView row in _transactionView)
            {
                string type = Convert.ToString(row["TypeName"]);

                decimal amount = row["Amount"] == DBNull.Value
                    ? 0m
                    : Convert.ToDecimal(row["Amount"]);

                if (type.Equals("Deposit",
                    StringComparison.OrdinalIgnoreCase))
                {
                    totalDeposits += amount;
                }
                else if (type.Equals("Withdraw",
                    StringComparison.OrdinalIgnoreCase) ||
                         type.Equals("Withdrawal",
                    StringComparison.OrdinalIgnoreCase))
                {
                    totalWithdrawals += amount;
                }

                netAmount += amount;
            }

            lblTotalTransactions.Text =
                totalTransactions.ToString("N0");

            lblTotalDeposits.Text =
                totalDeposits.ToString("N2") + " $";

            lblTotalWithdrawals.Text =
                totalWithdrawals.ToString("N2") + " $";

            lblNetAmount.Text =
                netAmount.ToString("N2") + " $";
        }

        //Calculate the total number of pages
        private int GetTotalPages()
        {
            if (_transactionView == null ||
            _transactionView.Count == 0)
                return 1;

            return (int)Math.Ceiling(
                (double)_transactionView.Count / PageSize);
        }
        //Display the current page
        private void LoadTransactionPage()
        {
            if (_transactionView == null)
                return;

            int totalPages = GetTotalPages();

            _currentPage = Math.Max(1,
                Math.Min(_currentPage, totalPages));

            int startIndex = (_currentPage - 1) * PageSize;

            DataTable pageTable = _transactionView.ToTable();

            DataTable result = pageTable.Clone();

            for (int i = startIndex;
                 i < Math.Min(startIndex + PageSize, pageTable.Rows.Count);
                 i++)
            {
                result.ImportRow(pageTable.Rows[i]);
            }

            dgvTransactions.DataSource = result;

            UpdatePaginationButtons();
            UpdateTransactionStatistics();
            StyleTransactionTypeCells();
        }
        //Create one reusable pagination button
        private void AddPaginationButton(string text, Action onClick, bool isActive = false)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(36, 32),
                MinimumSize = new Size(36, 32),
                Margin = new Padding(2),
                Padding = Padding.Empty,
                FlatStyle = FlatStyle.Flat,
                BackColor = isActive ? neonBlue : fieldColor,
                ForeColor = whiteText,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor =
                isActive ? neonCyan : neonBlue;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 65, 110);

            btn.Click += (sender, e) => onClick();

            flpPagination.Controls.Add(btn);
        }
        //Generate the pagination buttons dynamically
        private void UpdatePaginationButtons()
        {
            flpPagination.SuspendLayout();
            flpPagination.Controls.Clear();

            int totalPages = GetTotalPages();

            AddPaginationButton(" < ", () =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    LoadTransactionPage();
                }
            });

            AddPaginationButton(" << ", () =>
            {
                _currentPage = Math.Max(1, _currentPage - 5);
                LoadTransactionPage();
            });

            int startPage = Math.Max(1, _currentPage - 2);
            int endPage = Math.Min(totalPages, startPage + 4);

            startPage = Math.Max(1, endPage - 4);

            for (int page = startPage; page <= endPage; page++)
            {
                int selectedPage = page;

                AddPaginationButton(
                    page.ToString(),
                    () =>
                    {
                        _currentPage = selectedPage;
                        LoadTransactionPage();
                    },
                    page == _currentPage);
            }

            AddPaginationButton(" >> ", () =>
            {
                _currentPage = Math.Min(totalPages, _currentPage + 5);
                LoadTransactionPage();
            });

            AddPaginationButton(" > ", () =>
            {
                if (_currentPage < totalPages)
                {
                    _currentPage++;
                    LoadTransactionPage();
                }
            });

            flpPagination.ResumeLayout();
        }
        // ===== THEME COLORS =====
        private readonly Color bgColor = Color.FromArgb(5, 15, 32);
        private readonly Color fieldColor = Color.FromArgb(3, 20, 40);
        private readonly Color panelColor = Color.FromArgb(6, 27, 52);
        private readonly Color neonBlue = Color.FromArgb(0, 170, 255);
        private readonly Color neonCyan = Color.FromArgb(0, 235, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color mutedText = Color.FromArgb(155, 190, 220);
        private readonly Color dangerRed = Color.FromArgb(255, 45, 85);
        private readonly Color successGreen = Color.FromArgb(0, 255, 155);



        // ===== APPLY ALL DESIGNS =====
        private void ApplyTransactionHistoryDesign()
        {
            BackColor = bgColor;
            ForeColor = whiteText;
            Font = new Font("Segoe UI", 10F);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);
            DoubleBuffered = true;


            StyleComboBox(cmbTransactionType);

            // DateTimePickers
            StyleDateTimePicker(dtpFromDate);
            StyleDateTimePicker(dtpToDate);

            // Main buttons
            StylePrimaryButton(btnSearch);
            StyleRefreshButton(btnRefresh);
            StyleDangerButton(btnExit);


            StyleTextBox(txtAccountNumber);
            // DataGridView
            StyleDataGridView(dgvTransactions);


        }

        // ===== TEXTBOX =====
        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F);
            txt.Height = 36;

            txt.Enter += (s, e) =>
            {
                txt.BackColor = Color.FromArgb(8, 35, 65);
            };

            txt.Leave += (s, e) =>
            {
                txt.BackColor = fieldColor;
            };
        }

        // ===== COMBOBOX =====
        private void StyleComboBox(ComboBox cmb)
        {
            if (cmb == null) return;

            cmb.BackColor = fieldColor;
            cmb.ForeColor = whiteText;
            cmb.Font = new Font("Segoe UI", 9F);
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.IntegralHeight = false;
            cmb.DropDownHeight = 220;
            cmb.ItemHeight = 24;

            cmb.DrawItem -= ComboBox_DrawItem;
            cmb.DrawItem += ComboBox_DrawItem;
        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || e.Index < 0) return;

            bool selected = (e.State & DrawItemState.Selected) != 0;

            Color itemBackColor = selected
                ? Color.FromArgb(0, 65, 115)
                : fieldColor;

            using (SolidBrush brush = new SolidBrush(itemBackColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            TextRenderer.DrawText(
                e.Graphics,
                cmb.GetItemText(cmb.Items[e.Index]),
                cmb.Font,
                e.Bounds,
                whiteText,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter);

            e.DrawFocusRectangle();
        }

        // ===== DATETIME PICKER =====
        private void StyleDateTimePicker(DateTimePicker dtp)
        {
            if (dtp == null) return;

            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd/MM/yyyy";
            dtp.Font = new Font("Segoe UI", 9F);

            dtp.CalendarMonthBackground = fieldColor;
            dtp.CalendarForeColor = whiteText;
            dtp.CalendarTitleBackColor = Color.FromArgb(0, 50, 95);
            dtp.CalendarTitleForeColor = whiteText;
            dtp.CalendarTrailingForeColor = mutedText;
        }
        private void StyleRefreshButton(Button btn)
        {
            if (btn == null) return;

            btn.Size = new Size(115, 38);
            btn.MinimumSize = new Size(115, 38);
            btn.AutoSize = false;
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 65, 110);

            btn.BackColor = panelColor;
            btn.ForeColor = neonCyan;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
        }
        // ===== PRIMARY BUTTON =====
        private void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 75, 160);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 45, 110);

            btn.BackColor = Color.FromArgb(0, 55, 145);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 42;

            btn.MouseEnter -= PrimaryButton_MouseEnter;
            btn.MouseLeave -= PrimaryButton_MouseLeave;
            btn.MouseEnter += PrimaryButton_MouseEnter;
            btn.MouseLeave += PrimaryButton_MouseLeave;

        }

        private void PrimaryButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
                btn.FlatAppearance.BorderColor = Color.White;
        }

        private void PrimaryButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
                btn.FlatAppearance.BorderColor = neonCyan;
        }

        // ===== DANGER BUTTON =====
        private void StyleDangerButton(Button btn)
        {
            if (btn == null) return;

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = dangerRed;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(90, 10, 35);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(65, 5, 25);

            btn.BackColor = Color.FromArgb(45, 8, 25);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // ===== DATAGRIDVIEW =====
        private void StyleDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.SuspendLayout();

            dgv.BackgroundColor = bgColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.FromArgb(0, 85, 140);
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(5, 45, 80);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = whiteText;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(5, 45, 80);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                whiteText;

            // Cell style
            dgv.DefaultCellStyle.BackColor = bgColor;
            dgv.DefaultCellStyle.ForeColor = whiteText;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 65, 105);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);

            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(7, 25, 45);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = whiteText;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 65, 105);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.White;

            // Grid behavior
            dgv.RowTemplate.Height = 35;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;

            dgv.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            // Keep vertical scrolling, remove horizontal scrolling.
            dgv.ScrollBars = ScrollBars.Vertical;

            // Fit columns to available width.
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ResumeLayout();


            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgv.RowTemplate.Height = 35;
            dgv.ColumnHeadersHeight = 40;
            dgv.Dock = DockStyle.None;
            dgv.Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right;
        }

        // ===== TRANSACTION TYPE COLORS =====
        private void StyleTransactionTypeCells()
        {
            if (!dgvTransactions.Columns.Contains("TypeName"))
                return;

            foreach (DataGridViewRow row in dgvTransactions.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string type = Convert.ToString(
                    row.Cells["TypeName"].Value);

                DataGridViewCell cell = row.Cells["TypeName"];

                cell.Style.Font =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);

                if (type.Equals("Deposit",
                    StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.ForeColor = successGreen;
                }
                else if (type.Equals("Withdraw",
                    StringComparison.OrdinalIgnoreCase) ||
                         type.Equals("Withdrawal",
                    StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.ForeColor = dangerRed;
                }
                else if (type.StartsWith("Transfer",
                    StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.ForeColor = neonCyan;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtAccountNumber.Clear();
            cmbTransactionType.SelectedIndex = 0;

            dtpFromDate.Value = DateTime.Today.AddYears(-10);
            dtpToDate.Value = DateTime.Today;

            LoadTransactions();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyTransactionFilters();
        }

    }
}
 