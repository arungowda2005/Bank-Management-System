using BankingBusiness;

using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BANK_WITH_C_
{
    public partial class frmMainMenu : Form
    {
        private readonly clsDashboard _dashboardService =
    new clsDashboard(new DashboardDataAdapter());
        public frmMainMenu()
         {
                InitializeComponent();
            // Allow the dashboard to resize.
            this.AutoSize = false;
           
            this.MinimumSize = new Size(1100, 700);

            StyleAllMenuButtons();
            //ApplyUserPermissions();
            StyleDashboardPanels();
            SetupTransactionSummary();
            LoadTransactionSummary();
            SetupDateTimeWidget();
            LoadDashboardData();

            // Recalculate layout when the form changes size.
            this.Resize += (s, e) => ApplyResponsiveDashboardLayout();

            // Apply the first layout after the form is displayed.
            this.Shown += (s, e) => ApplyResponsiveDashboardLayout();

        }
        private void ApplyUserPermissions()
        {
            if (!clsCurrentUser.HasPermission("CanShowClient"))
            {
                panelSidebar.Controls.Remove(btneShowClient);
                panelSidebar.Controls.Remove(pictureBox33); 
                panelSidebar.Controls.Remove(btnDashboard);
                panelSidebar.Controls.Remove(pictureBox32); 
            }

            if (!clsCurrentUser.HasPermission("CanAddClient"))
            {
                panelSidebar.Controls.Remove(btneAddClient);
                panelSidebar.Controls.Remove(pictureBox35);
            }
            if (!clsCurrentUser.HasPermission("CanUpdateClient"))
            {
                panelSidebar.Controls.Remove(btneUpdateClient);
                panelSidebar.Controls.Remove(pictureBox36);
            }
            if (!clsCurrentUser.HasPermission("CanFindDeleteClient"))
            {
                panelSidebar.Controls.Remove(btneFindCient);
                panelSidebar.Controls.Remove(pictureBox34);
            }
            if (!clsCurrentUser.HasPermission("CanManageUser"))
            {
                panelSidebar.Controls.Remove(btneManageUsers);
                panelSidebar.Controls.Remove(pictureBox37);
            }
            if (!clsCurrentUser.HasPermission("CanTransaction"))
            {
                panelSidebar.Controls.Remove(btnTransactionCenter);
                panelSidebar.Controls.Remove(pictureBox38);
            }
            if (!clsCurrentUser.HasPermission("CanShowClient"))
            {
                panelSidebar.Controls.Remove(btnHistoryTransaction);
                panelSidebar.Controls.Remove(pictureBox42);
            }
            // Current user
            if (clsCurrentUser.User != null)
                lblUser.Text = clsCurrentUser.User.Username;
        }
      

        private void LoadDashboardData()
        {
            try
            {
                // KPI cards
                lblTotalUsers.Text =
                    _dashboardService.GetTotalUsers().ToString("N0");

                lblTotalClients.Text =
                    _dashboardService.GetTotalClients().ToString("N0");

                lblTransactions.Text =
                    _dashboardService.GetTotalTransactions().ToString("N0");

                lblTotalBalance.Text =
                    _dashboardService.GetTotalBalance().ToString("N2") + "$";

                // Recent transactions
                DataGridView dgv =
                     pnlRecentTransactions.Controls
                        .Find("dgvRecentTransactions", true)
                        .FirstOrDefault() as DataGridView;

                if (dgv != null)
                {
                    // Remove the manually created columns.
                    dgv.Columns.Clear();

                    // Generate columns from the database DataTable.
                    dgv.AutoGenerateColumns = true;
                    dgv.DataSource = _dashboardService.GetRecentTransactions();

                    // Format the Amount column.
                    if (dgv.Columns.Contains("Amount"))
                    {
                        dgv.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    }

                    // Format the Date column.
                    if (dgv.Columns.Contains("Date"))
                    {
                        dgv.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    }
                }

                // Transaction summary counts
                DataTable summary = _dashboardService.GetTransactionSummary();

                int deposits = 0;
                int withdrawals = 0;
                int transfers = 0;

                foreach (DataRow row in summary.Rows)
                {
                    string type = row["TypeName"].ToString().Trim().ToLowerInvariant();
                    int count = Convert.ToInt32(row["TransactionCount"]);

                    if (type.Contains("deposit"))
                        deposits += count;
                    else if (type.Contains("withdraw"))
                        withdrawals += count;
                    else if (type.Contains("transfer"))
                        transfers += count;
                }

                      
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load dashboard data.\n\n" + ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btneShowClient_Click(object sender, EventArgs e)
        {
            if (clsCurrentUser.HasPermission("CanShowClient"))
            {
                frmShowClients frmShowClient = new frmShowClients();
                frmShowClient.ShowDialog();
            }
            else
            {
                MessageBox.Show("You don't have permission to show clients.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btneFindCient_Click(object sender, EventArgs e)
        {
            if (clsCurrentUser.HasPermission("CanFindDeleteClient"))
            {
                frmFindAndDeleteClient frmFindClient = new frmFindAndDeleteClient();
                frmFindClient.ShowDialog();
            }
            else
            {
                MessageBox.Show("You don't have permission to find/delete clients.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btneAddClient_Click(object sender, EventArgs e)
        {
            frmAddUpdateClients frmAddClients = new frmAddUpdateClients();
            frmAddClients.ShowDialog();
        }

        private void btneUpdateClient_Click(object sender, EventArgs e)
        {

            if (clsCurrentUser.HasPermission("CanUpdateClient"))
            {
                frmUpdateClients frmUpdateClients = new frmUpdateClients();
                frmUpdateClients.ShowDialog();
            }
            else
            {
                MessageBox.Show("You don't have permission to update clients.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btneManageClient_Click(object sender, EventArgs e)
        {
            if (clsCurrentUser.HasPermission("CanManageUser"))
            {
                frmManageUsers frmManageUsers = new frmManageUsers();
                frmManageUsers.ShowDialog();
            }
            else
            {
                MessageBox.Show("You don't have permission to manage users.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void StyleDashboardPanels()
        {
            Color background = Color.FromArgb(11, 26, 48);
            Color panelColor = Color.FromArgb(8, 22, 42);
            Color neonBlue = Color.FromArgb(0, 170, 255);
            Color whiteText = Color.FromArgb(235, 245, 255);
            Color mutedText = Color.FromArgb(155, 180, 205);

            // Panel backgrounds
           

            pnlRecentTransactions.BackColor = background;
            pnlRecentTransactions.BorderStyle = BorderStyle.None;

            panelTransactionSummary.BackColor = background;
            panelTransactionSummary.BorderStyle = BorderStyle.None;

            // Remove old dynamically created controls if this method runs again.
            pnlRecentTransactions.Controls.Clear();
            panelTransactionSummary.Controls.Clear();



            // Transactions table
            DataGridView dgvRecentTransactions = new DataGridView
            {
                Name = "dgvRecentTransactions",

                Size = new Size(
                    Math.Max(200, pnlRecentTransactions.ClientSize.Width),
                    Math.Max(200, pnlRecentTransactions.ClientSize.Height)
                ),

                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,

                BackgroundColor = Color.FromArgb(8, 22, 42),
                ForeColor = Color.FromArgb(235, 245, 255),
                GridColor = Color.FromArgb(35, 65, 95),
                BorderStyle = BorderStyle.None,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoGenerateColumns = true,

                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,

                ColumnHeadersHeight = 28,
                RowTemplate = { Height = 23 }
            };

            // Column styling
            dgvRecentTransactions.ColumnHeadersDefaultCellStyle.BackColor = background;
            dgvRecentTransactions.ColumnHeadersDefaultCellStyle.ForeColor = neonBlue;
            dgvRecentTransactions.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvRecentTransactions.DefaultCellStyle.BackColor = panelColor;
            dgvRecentTransactions.DefaultCellStyle.ForeColor = whiteText;
            dgvRecentTransactions.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(15, 65, 100);
            dgvRecentTransactions.DefaultCellStyle.SelectionForeColor = whiteText;

            dgvRecentTransactions.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(11, 30, 52);

           

            pnlRecentTransactions.Controls.Add(dgvRecentTransactions);


        }


        private void SetupTransactionSummary()
        {
            // Clear the panel's old content.
            panelTransactionSummary.Controls.Clear();

            panelTransactionSummary.BackColor = Color.FromArgb(11, 26, 48);

            // Summary title
            Label title = new Label
            {
                Text = "TRANSACTION SUMMARY",
                ForeColor = Color.White,
                Font = new Font("Impact", 15),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(18, 0, 0, 0)
            };

            // Chart area
            Panel chartArea = new Panel
            {
                Dock = DockStyle.Fill,
                
                Padding = new Padding(15)
            };

            chartArea.Paint += TransactionSummary_Paint;
            panelTransactionSummary.BackColor = Color.FromArgb(11, 25, 49);

            chartArea.BackColor = Color.FromArgb(11, 25, 49);
            
            // Legend
            FlowLayoutPanel legend = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(12, 8, 5, 5),
                BackColor = Color.FromArgb(11, 26, 48)
            };

            legend.Controls.Add(CreateLegendItem("Deposits", Color.DeepSkyBlue));
            legend.Controls.Add(CreateLegendItem("Withdrawals", Color.MediumTurquoise));
            legend.Controls.Add(CreateLegendItem("Transfers", Color.Orange));

            panelTransactionSummary.Controls.Add(chartArea);
            panelTransactionSummary.Controls.Add(legend);
            panelTransactionSummary.Controls.Add(title);

            panelTransactionSummary.Resize += (s, e) => chartArea.Invalidate();

            panelTransactionSummary.Invalidate();
        }

        private Control CreateLegendItem(string text, Color color)
        {
            FlowLayoutPanel item = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(5, 5, 12, 5),
                BackColor = Color.Transparent
            };

            Panel colorBox = new Panel
            {
                Size = new Size(12, 12),
                BackColor = color,
                Margin = new Padding(0, 4, 5, 0)
            };

            Label label = new Label
            {
                Text = text,
                ForeColor = Color.WhiteSmoke,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F)
            };

            item.Controls.Add(colorBox);
            item.Controls.Add(label);

            return item;
        }
        private int _depositCount;
        private int _withdrawalCount;
        private int _transferCount;
        private void LoadTransactionSummary()
        {
            DataTable summary = _dashboardService.GetTransactionSummary();

            _depositCount = 0;
            _withdrawalCount = 0;
            _transferCount = 0;

            foreach (DataRow row in summary.Rows)
            {
                string type = row["TypeName"]
                    .ToString()
                    .Trim()
                    .ToLowerInvariant();

                int count = Convert.ToInt32(row["TransactionCount"]);

                if (type.Contains("deposit"))
                    _depositCount += count;
                else if (type.Contains("withdraw"))
                    _withdrawalCount += count;
                else if (type.Contains("transfer"))
                    _transferCount += count;
            }

            panelTransactionSummary.Invalidate();
        }
        private void TransactionSummary_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = ((Control)sender).ClientSize.Width;
            int height = ((Control)sender).ClientSize.Height;

            if (width < 150 || height < 150)
                return;

            float[] values =
            {
        _depositCount,
        _withdrawalCount,
        _transferCount
    };

            Color[] colors =
            {
        Color.DeepSkyBlue,
        Color.MediumTurquoise,
        Color.Orange
    };

            float total = values.Sum();

            int diameter = Math.Min(width - 50, height - 45);
            diameter = Math.Min(diameter, 260);

            if (diameter < 80)
                return;

            int x = (width - diameter) / 2;
            int y = Math.Max(5, (height - diameter) / 2);

            Rectangle rect = new Rectangle(x, y, diameter, diameter);

            if (total > 0)
            {
                float startAngle = -90;

                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] <= 0)
                        continue;

                    float sweepAngle = values[i] / total * 360f;

                    using (SolidBrush brush = new SolidBrush(colors[i]))
                    {
                        g.FillPie(brush, rect, startAngle, sweepAngle);
                    }

                    startAngle += sweepAngle;
                }
            }
            else
            {
                using (Pen pen = new Pen(Color.FromArgb(35, 65, 95), 2))
                {
                    g.DrawEllipse(pen, rect);
                }
            }

            // Donut hole
            int holeSize = diameter / 2;

            Rectangle hole = new Rectangle(
                x + (diameter - holeSize) / 2,
                y + (diameter - holeSize) / 2,
                holeSize,
                holeSize);

            using (SolidBrush brush =
                   new SolidBrush(Color.FromArgb(11, 26, 48)))
            {
                g.FillEllipse(brush, hole);
            }

            // Show the real total transaction count in the center
            string centerText = total.ToString("N0");

            using (Font font = new Font("Segoe UI", 15, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                SizeF size = g.MeasureString(centerText, font);

                g.DrawString(
                    centerText,
                    font,
                    brush,
                    x + (diameter - size.Width) / 2,
                    y + (diameter - size.Height) / 2);
            }
        }


        private Color menuBackground = Color.FromArgb(8, 24, 45);
        private Color neonBlue = Color.FromArgb(0, 174, 255);
        private Color hoverBlue = Color.FromArgb(0, 125, 255);
        private Color dangerRed = Color.FromArgb(255, 55, 85);

        private void StyleMenuButton(
            Button btn,
            bool isLogout = false)
        {
            Color borderColor = isLogout ? dangerRed : neonBlue;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.BackColor = Color.FromArgb(8, 24, 45);
            btn.ForeColor = Color.FromArgb(235, 245, 255);

           

            // Center the text inside the button.
            btn.TextAlign = ContentAlignment.MiddleCenter;

            // Keep the icon on the left if it belongs to the button.
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn.Image = null;
            btn.Padding = Padding.Empty;
            btn.Margin = new Padding(0);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            // Red logout accent
            if (isLogout)
            {
                btn.ForeColor = Color.FromArgb(255, 210, 220);
            }

            // Redraw rounded border and glow
            btn.Paint -= MenuButton_Paint;
            btn.Paint += MenuButton_Paint;

            btn.Resize -= MenuButton_Resize;
            btn.Resize += MenuButton_Resize;

            btn.Invalidate();
        }

        private void MenuButton_Resize(object sender, EventArgs e)
        {
            ((Control)sender).Invalidate();
        }

        private void MenuButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null || btn.Width < 10 || btn.Height < 10)
                return;

            bool isLogout = btn.Name.ToLower().Contains("logout");

            Color borderColor = isLogout ? dangerRed : neonBlue;

            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(
                1, 1, btn.Width - 3, btn.Height - 3);

            int radius = 10;
            int d = radius * 2;

            using (System.Drawing.Drawing2D.GraphicsPath path =
                new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                using (Pen glow = new Pen(
                    Color.FromArgb(45, borderColor), 3))
                {
                    e.Graphics.DrawPath(glow, path);
                }

                using (Pen border = new Pen(borderColor, 1.2F))
                {
                    e.Graphics.DrawPath(border, path);
                }
            }
        }

        private void StyleAllMenuButtons()
        {
            StyleMenuButton(btnDashboard);
            StyleMenuButton(btneShowClient);
            StyleMenuButton(btneFindCient);
            StyleMenuButton(btneUpdateClient);
            StyleMenuButton(btneAddClient);
            StyleMenuButton(btneManageUsers);
            StyleMenuButton(btnTransactionCenter);
            StyleMenuButton(btnHistoryTransaction);
            StyleMenuButton(btneLogOut, true);
        }

        private System.Windows.Forms.Timer dateTimeTimer;

        private void SetupDateTimeWidget()
        {
            // Use the pnlDateTime panel you already created in the Designer.
            pnlDateTime.BackColor = Color.FromArgb(8, 24, 45);
            pnlDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Find the labels already inside the panel.
            Label lblDate = pnlDateTime.Controls
                .Find("lblDate", true)
                .FirstOrDefault() as Label;

            Label lblTime = pnlDateTime.Controls
                .Find("lblTime", true)
                .FirstOrDefault() as Label;

            // Use existing Designer labels if their names are lblDate and lblTime.
            // Otherwise, create labels inside the existing panel.
            if (lblDate == null)
            {
                lblDate = new Label
                {
                    Name = "lblDate",
                    AutoSize = false,
                    Size = new Size(135, 20),
                    Location = new Point(5, 5),
                    BackColor = Color.Transparent
                };

                pnlDateTime.Controls.Add(lblDate);
            }

            if (lblTime == null)
            {
                lblTime = new Label
                {
                    Name = "lblTime",
                    AutoSize = false,
                    Size = new Size(135, 20),
                    Location = new Point(5, 25),
                    BackColor = Color.Transparent
                };

                pnlDateTime.Controls.Add(lblTime);
            }

            // Style the labels.
            lblDate.ForeColor = Color.LightCyan;
            lblDate.Font = new Font("Segoe UI", 12F);
            lblDate.TextAlign = ContentAlignment.MiddleCenter;

            lblTime.ForeColor = Color.White;
            lblTime.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTime.TextAlign = ContentAlignment.MiddleCenter;

            // Update date and time.
            void UpdateDateTime()
            {
                DateTime now = DateTime.Now;

                lblDate.Text = now.ToString("ddd, dd MMM yyyy");
                lblTime.Text = now.ToString("HH:mm:ss");
            }

            UpdateDateTime();

            // Prevent multiple timers if the method is called again.
            if (dateTimeTimer != null)
            {
                dateTimeTimer.Stop();
                dateTimeTimer.Dispose();
            }

            dateTimeTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };

            dateTimeTimer.Tick += (sender, e) => UpdateDateTime();
            dateTimeTimer.Start();
        }

       
        private void btnTransactionCenter_Click(object sender, EventArgs e)
        {
            frmTransactionCenter frmManageUsers = new frmTransactionCenter();
            frmManageUsers.ShowDialog();
        }

        private void btneLogOut_Click(object sender, EventArgs e)
        {
            // Clear the current user's session.
            clsCurrentUser.Logout();

            // Hide the main menu.
            this.Hide();

            // Open the login form.
            using (frmLogin loginForm = new frmLogin())
            {
                loginForm.ShowDialog();
            }

            // Close the main menu after login form closes.
            this.Close();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            this.Activate();

            // Refresh dashboard by reloading the form
            this.Hide();

            frmMainMenu newDashboard = new frmMainMenu();
            newDashboard.Show();

           
        }


        private void ApplyResponsiveDashboardLayout()
        {
            if (this.WindowState == FormWindowState.Minimized)
                return;

            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            int margin = 14;
            int gap = 16;

            // ==========================================
            // 1. SIDEBAR
            // ==========================================

            int sidebarWidth = 292;

            panelSidebar.SetBounds(
                0, 0,
                sidebarWidth,
                formHeight
            );

            neonPanel9.SetBounds(
                18, 15,
                sidebarWidth - 36,
                135
            );

            

            // ==========================================
            // MENU ITEMS - DYNAMIC RESPONSIVE LAYOUT
            // ==========================================

            // Store only menu items that still exist in the sidebar.
            List<Tuple<Button, PictureBox>> menuItems =
                new List<Tuple<Button, PictureBox>>();

            void AddMenuItem(Button button, PictureBox icon)
            {
                if (panelSidebar.Controls.Contains(button) &&
                    panelSidebar.Controls.Contains(icon))
                {
                    menuItems.Add(Tuple.Create(button, icon));
                }
            }

            // Add items in the desired display order.
            AddMenuItem(btnDashboard, pictureBox32);
            AddMenuItem(btneShowClient, pictureBox33);
            AddMenuItem(btneFindCient, pictureBox34);
            AddMenuItem(btneAddClient, pictureBox35);
            AddMenuItem(btneUpdateClient, pictureBox36);
            AddMenuItem(btneManageUsers, pictureBox37);
            AddMenuItem(btnTransactionCenter, pictureBox38);
            AddMenuItem(btnHistoryTransaction, pictureBox42);

            // Menu positioning.
            int menuTop = 165;
            int menuBottom = formHeight - 85;

            int buttonHeight = 48;
            int menuGap = 9;
            int buttonWidth = sidebarWidth - 48;

            int itemCount = menuItems.Count;

            if (itemCount > 0)
            {
                int availableMenuHeight = menuBottom - menuTop;

                // Calculate spacing based on remaining menu items.
                int totalGaps = (itemCount - 1) * menuGap;

                // Adjust button height if necessary.
                buttonHeight = Math.Min(
                    buttonHeight,
                    (availableMenuHeight - totalGaps) / itemCount
                );

                buttonHeight = Math.Max(38, buttonHeight);

                // Position only the remaining menu items.
                for (int i = 0; i < itemCount; i++)
                {
                    int y = menuTop + i * (buttonHeight + menuGap);

                    Button button = menuItems[i].Item1;
                    PictureBox icon = menuItems[i].Item2;

                    button.SetBounds(
                        24,
                        y,
                        buttonWidth,
                        buttonHeight
                    );

                    icon.SetBounds(
                        40,
                        y + (buttonHeight - 36) / 2,
                        36,
                        36
                    );
                }
            }

            // ==========================================
            // LOGOUT - ALWAYS AT THE BOTTOM
            // ==========================================

            int logoutHeight = 52;
            int logoutBottomMargin = 20;

            int logoutY = panelSidebar.ClientSize.Height
                          - logoutHeight
                          - logoutBottomMargin;

            btneLogOut.SetBounds(
                24,
                logoutY,
                buttonWidth,
                logoutHeight
            );

            pictureBox43.SetBounds(
                40,
                logoutY + (logoutHeight - 36) / 2,
                36,
                36
            );
            // ==========================================
            // 2. MAIN CONTENT AREA
            // ==========================================

            int contentX = sidebarWidth + gap;
            int contentWidth = formWidth - contentX - margin;

            if (contentWidth <= 0)
                return;

            // ==========================================
            // 3. HEADER
            // ==========================================

            int headerHeight = 125;

            panelHeader.SetBounds(
                contentX,
                margin,
                contentWidth,
                headerHeight
            );

            // Dashboard title
            pictureBox48.SetBounds(22, 27, 68, 68);
            pictureBox48.SizeMode = PictureBoxSizeMode.Zoom;

            label38.SetBounds(105, 27, 250, 28);
            label39.SetBounds(105, 63, 300, 28);

            // Right-side information panels
            int panelHeight = 82;
            int userWidth = 215;
            int dateWidth = 235;
            
            int rightMargin = 14;

            int panelY = (panelHeader.ClientSize.Height - panelHeight) / 2;

            pnlDateTime.SetBounds(
                panelHeader.ClientSize.Width - dateWidth - rightMargin,
                panelY,
                dateWidth,
                panelHeight
            );

            neonPanel13.SetBounds(
                pnlDateTime.Left - userWidth - gap,
                panelY,
                userWidth,
                panelHeight
            );

            ApplyHeaderResponsiveLayout();

            // ==========================================
            // 4. KPI CARDS
            // ==========================================

            int cardsY = margin + headerHeight + gap;
            int cardsHeight = 105;

            int cardGap = 12;

            if (contentWidth >= 1100)
            {
                // WIDE SCREEN: FOUR CARDS IN ONE ROW.

                int cardWidth = (contentWidth - cardGap * 3) / 4;

                neonPanel6.SetBounds(
                    contentX, cardsY,
                    cardWidth, cardsHeight
                );

                neonPanel3.SetBounds(
                    contentX + cardWidth + cardGap, cardsY,
                    cardWidth, cardsHeight
                );

                neonPanel5.SetBounds(
                    contentX + (cardWidth + cardGap) * 2, cardsY,
                    cardWidth, cardsHeight
                );

                neonPanel4.SetBounds(
                    contentX + (cardWidth + cardGap) * 3, cardsY,
                    cardWidth, cardsHeight
                );
            }
            else
            {
                // SMALLER SCREEN: TWO COLUMNS.

                int cardWidth = (contentWidth - cardGap) / 2;
                int secondRowY = cardsY + cardsHeight + cardGap;

                neonPanel6.SetBounds(
                    contentX, cardsY,
                    cardWidth, cardsHeight
                );

                neonPanel3.SetBounds(
                    contentX + cardWidth + cardGap, cardsY,
                    cardWidth, cardsHeight
                );

                neonPanel5.SetBounds(
                    contentX, secondRowY,
                    cardWidth, cardsHeight
                );

                neonPanel4.SetBounds(
                    contentX + cardWidth + cardGap, secondRowY,
                    cardWidth, cardsHeight
                );
            }

            // ==========================================
            // 5. RECENT TRANSACTIONS + SUMMARY
            // ==========================================

            int bottomY;

            if (contentWidth >= 1100)
                bottomY = cardsY + cardsHeight + gap;
            else
                bottomY = cardsY + (cardsHeight * 2) + (cardGap * 2);

            int bottomHeight = formHeight - bottomY - margin;

            bottomHeight = Math.Max(180, bottomHeight);

            int recentWidth = (int)(contentWidth * 0.58);
            int summaryWidth = contentWidth - recentWidth - gap;

            pnlRecentTrans.SetBounds(
                contentX,
                bottomY,
                recentWidth,
                bottomHeight
            );
            pnlRecentTrans.BackColor =
    Color.FromArgb(11, 25, 49);

            pnlRecentTrans.BorderColor =
                Color.FromArgb(0, 150, 255);

            pnlRecentTrans.BorderThickness = 2;
            pnlRecentTrans.BorderRadius = 10;
            pnlRecentTrans.GlowSize = 8;
            neonPanel8.SetBounds(
                contentX + recentWidth + gap,
                bottomY,
                summaryWidth,
                bottomHeight
            );

            // ==========================================
            // 6. RECENT TRANSACTIONS INTERNAL PANEL
            // ==========================================

            // Keep the Recent Transactions title visible.
            pnlRecentTransactions.BackColor =
        Color.FromArgb(11, 25, 49);

            pnlRecentTransactions.BorderStyle =
                BorderStyle.None;

            pnlRecentTransactions.SetBounds(
      20,                                      // Left
      65,                                      // Top
      pnlRecentTrans.ClientSize.Width - 40,    // Width
      pnlRecentTrans.ClientSize.Height - 85   // Height
  );

            // Find the dynamically created DataGridView.
            DataGridView recentGrid =
                pnlRecentTransactions.Controls
                    .Find("dgvRecentTransactions", true)
                    .FirstOrDefault() as DataGridView;


            if (recentGrid != null)
            {
                recentGrid.Dock = DockStyle.Fill;
                int leftMargin = 24;
                int gridRightMargin = 12;

                recentGrid.Dock = DockStyle.None;
                recentGrid.Margin = new Padding(0);
                recentGrid.SetBounds(
                    leftMargin,
                    5,
                    pnlRecentTransactions.ClientSize.Width
                        - leftMargin - gridRightMargin,
                    pnlRecentTransactions.ClientSize.Height - 10
                );

                recentGrid.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Bottom |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                // Remove the grid's external border.
                recentGrid.BorderStyle = BorderStyle.None;
            }

            // ==========================================
            // 7. TRANSACTION SUMMARY
            // ==========================================

            panelTransactionSummary.Dock = DockStyle.Fill;

            // Redraw the chart at its new size.
            panelTransactionSummary.Invalidate();


        }
        private void ApplyHeaderResponsiveLayout()
        {
            // =====================================
            // CURRENT USER
            // =====================================

            int userW = neonPanel13.ClientSize.Width;
            int userH = neonPanel13.ClientSize.Height;

            pictureBox46.SetBounds(
                14,
                (userH - 48) / 2,
                48,
                48
            );

            pictureBox46.SizeMode = PictureBoxSizeMode.Zoom;

            label37.AutoSize = false;
            label37.SetBounds(75, 18, userW - 87, 24);
            label37.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label37.ForeColor = Color.White;
            label37.TextAlign = ContentAlignment.MiddleLeft;

            lblUser.AutoSize = false;
            lblUser.SetBounds(75, 44, userW - 87, 24);
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = Color.DeepSkyBlue;
            lblUser.TextAlign = ContentAlignment.MiddleLeft;

            // =====================================
            // DATE AND TIME
            // =====================================

            int dateW = pnlDateTime.ClientSize.Width;
            int dateH = pnlDateTime.ClientSize.Height;

            pictureBox47.SetBounds(
                13,
                (dateH - 42) / 2,
                42,
                42
            );

            pictureBox47.SizeMode = PictureBoxSizeMode.Zoom;

            lblDate.AutoSize = false;
            lblDate.SetBounds(62, 16, dateW - 72, 23);
            lblDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDate.ForeColor = Color.White;
            lblDate.TextAlign = ContentAlignment.MiddleCenter;

            lblTime.AutoSize = false;
            lblTime.SetBounds(62, 43, dateW - 72, 23);
            lblTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTime.ForeColor = Color.White;
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            neonPanel13.BackColor = Color.FromArgb(11, 26, 48);
            pnlDateTime.BackColor = Color.FromArgb(11, 26, 48);

            neonPanel13.BorderRadius = 12;
            pnlDateTime.BorderRadius = 12;

            neonPanel13.BorderThickness = 2;
            pnlDateTime.BorderThickness = 2;

            neonPanel13.GlowSize = 5;
            pnlDateTime.GlowSize = 5;
            int panelWidth = neonPanel9.ClientSize.Width;

            // Bank logo - same position horizontally, slightly higher.
            pictureBox25.SetBounds(
                24,
                25,
                77,
                80
            );

            pictureBox25.SizeMode = PictureBoxSizeMode.Zoom;

            // MAIN MENU - same horizontal alignment, slightly higher.
            label34.SetBounds(
                116,
                41,
                104,
                26
            );

            // Bank Management System - same alignment, slightly higher.
            label35.SetBounds(
                107,
                77,
                128,
                15
            );
        }
        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            if (!clsCurrentUser.IsLoggedIn)
            {
                MessageBox.Show(
                    "Please log in first.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            //ApplyUserPermissions();
        }


        private void btnHistoryTransaction_Click(object sender, EventArgs e)
        {
            frmHistoryTransaction frmHistoryTransaction = new frmHistoryTransaction();
            frmHistoryTransaction.ShowDialog();
        }
    }

}

