using System;
using System.Drawing;
using System.Windows.Forms;

namespace AplikasiKasirKantinSekolah.Theme
{
    public static class ThemeManager
    {
        public static void InitializeForm(Form form)
        {
            form.BackColor = ColorScheme.Background;
            form.ForeColor = ColorScheme.TextPrimary;
            form.Font = StyleManager.RegularFont;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.StartPosition = FormStartPosition.CenterScreen;

            foreach (Control control in form.Controls)
            {
                StyleManager.ApplyToControl(control);
            }
        }

        public static void ApplyLoginLayout(Form form)
        {
            InitializeForm(form);
            form.Size = new Size(950, 600);

            // Left Panel (Branding)
            Panel leftPanel = new Panel
            {
                Size = new Size(400, form.ClientSize.Height),
                Location = new Point(0, 0),
                BackColor = ColorScheme.Primary,
                Dock = DockStyle.Left
            };
            form.Controls.Add(leftPanel);

            Label brandTitle = new Label
            {
                Text = "⚡ KASIR\nKANTIN",
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = ColorScheme.Background,
                AutoSize = false,
                Size = new Size(350, 160),
                TextAlign = ContentAlignment.MiddleCenter
            };
            // Center label in left panel
            brandTitle.Location = new Point((leftPanel.Width - brandTitle.Width) / 2, 160);
            leftPanel.Controls.Add(brandTitle);

            Label brandSubtitle = new Label
            {
                Text = "Sistem Manajemen Penjualan\nSekolah Modern",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.FromArgb(230, 230, 230),
                AutoSize = false,
                Size = new Size(350, 70),
                TextAlign = ContentAlignment.TopCenter
            };
            brandSubtitle.Location = new Point((leftPanel.Width - brandSubtitle.Width) / 2, 330);
            leftPanel.Controls.Add(brandSubtitle);

            // Right Panel (Form)
            Panel rightPanel = new Panel
            {
                BackColor = ColorScheme.Background,
                Dock = DockStyle.Fill
            };
            form.Controls.Add(rightPanel);
            rightPanel.BringToFront(); // Ensure right panel is on top if needed

            // Calculate center of right panel
            int inputWidth = 340;
            // Since rightPanel fills the remaining space, we center relative to its width
            // NOTE: DockStyle.Fill might not update Width immediately in constructor, calculating manually
            int rightPanelWidth = form.ClientSize.Width - leftPanel.Width; 
            int startX = (rightPanelWidth - inputWidth) / 2;
            int currentY = 60;

            Control title = FindControl(form, "label1");
            if (title != null)
            {
                title.Parent = rightPanel;
                title.Text = "🔐 Login Sistem";
                title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
                title.ForeColor = ColorScheme.Primary;
                title.AutoSize = true;
                // Center title
                title.Location = new Point((rightPanelWidth - title.Width) / 2, currentY);
                currentY += title.Height + 10;
            }

            Control subtitle = FindControl(form, "label2");
            if (subtitle != null)
            {
                subtitle.Parent = rightPanel;
                subtitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                subtitle.ForeColor = ColorScheme.TextSecondary;
                subtitle.AutoSize = true;
                // Center subtitle
                subtitle.Location = new Point((rightPanelWidth - subtitle.Width) / 2, currentY);
                currentY += 60;
            }

            Control userLabel = FindControl(form, "label3");
            Control userTextBox = FindControl(form, "txtUsername");
            if (userLabel != null)
            {
                userLabel.Parent = rightPanel;
                userLabel.Text = "👤 Username";
                userLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                userLabel.ForeColor = ColorScheme.TextPrimary;
                userLabel.Location = new Point(startX, currentY);
                currentY += userLabel.Height + 5;
            }
            if (userTextBox != null)
            {
                userTextBox.Parent = rightPanel;
                userTextBox.Location = new Point(startX, currentY);
                userTextBox.Width = inputWidth;
                userTextBox.Height = 35;
                currentY += userTextBox.Height + 25;
            }

            Control passLabel = FindControl(form, "label4");
            Control passTextBox = FindControl(form, "txtPassword");
            if (passLabel != null)
            {
                passLabel.Parent = rightPanel;
                passLabel.Text = "🔑 Password";
                passLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                passLabel.ForeColor = ColorScheme.TextPrimary;
                passLabel.Location = new Point(startX, currentY);
                currentY += passLabel.Height + 5;
            }
            if (passTextBox != null)
            {
                passTextBox.Parent = rightPanel;
                passTextBox.Location = new Point(startX, currentY);
                passTextBox.Width = inputWidth;
                passTextBox.Height = 35;
                currentY += passTextBox.Height + 40;
            }

            Control loginButton = FindControl(form, "btnLogin");
            if (loginButton != null)
            {
                loginButton.Parent = rightPanel;
                loginButton.Text = "🚀 MASUK SEKARANG";
                loginButton.Location = new Point(startX, currentY);
                loginButton.Width = inputWidth;
                loginButton.Height = 50;
                loginButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                loginButton.BackColor = ColorScheme.Primary;
                loginButton.ForeColor = ColorScheme.Background;
                currentY += 65;
            }

            Control exitButton = FindControl(form, "btnKeluar");
            if (exitButton != null)
            {
                exitButton.Parent = rightPanel;
                exitButton.Text = "❌ Keluar Aplikasi";
                exitButton.Location = new Point(startX, currentY);
                exitButton.Width = inputWidth;
                exitButton.Height = 40;
            }

            Control footer = FindControl(form, "label5");
            if (footer != null)
            {
                footer.Parent = rightPanel;
                footer.ForeColor = ColorScheme.TextDisabled;
                footer.Location = new Point((rightPanelWidth - footer.Width) / 2, form.ClientSize.Height - 40);
            }
        }

        public static void ApplyDashboardLayout(Form form)
        {
            InitializeForm(form);
            form.Size = new Size(1100, 750);

            Panel topBar = new Panel
            {
                Size = new Size(form.ClientSize.Width, 110), // Increased height for better spacing
                Location = new Point(0, 0),
                BackColor = ColorScheme.Surface,
                Dock = DockStyle.Top
            };
            topBar.Paint += (sender, e) =>
            {
                e.Graphics.DrawLine(new Pen(ColorScheme.BorderLight, 2),
                    0, topBar.Height - 2, topBar.Width, topBar.Height - 2);
            };
            form.Controls.Add(topBar);

            Control title = FindControl(form, "label1");
            if (title != null)
            {
                title.Parent = topBar;
                title.Text = "📊 DASHBOARD KASIR";
                title.Font = new Font("Segoe UI", 22, FontStyle.Bold); // Slightly larger
                title.ForeColor = ColorScheme.Primary;
                title.AutoSize = true;
                title.Location = new Point(40, 15);
            }

            Control greeting = FindControl(form, "lblSapaan");
            if (greeting != null)
            {
                greeting.Parent = topBar;
                greeting.Font = new Font("Segoe UI", 14, FontStyle.Bold); // Prominent greeting
                greeting.ForeColor = ColorScheme.Success;
                greeting.AutoSize = true;
                greeting.Location = new Point(40, 60); // Moved to Left
                greeting.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            Control subtitle = FindControl(form, "label3");
            if (subtitle != null)
            {
                subtitle.Parent = topBar;
                subtitle.Font = new Font("Segoe UI", 10, FontStyle.Italic);
                subtitle.ForeColor = ColorScheme.TextSecondary;
                subtitle.AutoSize = true;
                subtitle.Location = new Point(300, 68); // Beside greeting or below
                // Actually, let's put it next to the greeting or hide it if redundant. 
                // Let's place it next to greeting for now.
            }

            Control logoutButton = FindControl(form, "btnLogout");
            if (logoutButton != null)
            {
                logoutButton.Parent = topBar;
                logoutButton.Location = new Point(form.ClientSize.Width - 140, 35);
                logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                logoutButton.Size = new Size(120, 40);
                logoutButton.Text = "🔓 Logout";
                logoutButton.BackColor = ColorScheme.Danger;
                logoutButton.ForeColor = Color.White;
                logoutButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            int cardWidth = 400;
            int cardHeight = 180;
            int spacing = 40;
            int startX = (form.ClientSize.Width - (cardWidth * 2 + spacing)) / 2;
            int startY = 150;

            Control menuButtonControl = FindControl(form, "btnMenu");
            if (menuButtonControl != null && menuButtonControl is Button)
            {
                Button menuButton = (Button)menuButtonControl;
                menuButton.Size = new Size(cardWidth, cardHeight);
                menuButton.Location = new Point(startX, startY);
                menuButton.Text = "🍕 MASTER MENU\n\nKelola Daftar Menu & Harga";
                menuButton.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                menuButton.BackColor = ColorScheme.Warning;
                menuButton.ForeColor = Color.White;
                menuButton.TextAlign = ContentAlignment.MiddleCenter;
            }

            Control categoryButtonControl = FindControl(form, "btnKategori");
            if (categoryButtonControl != null && categoryButtonControl is Button)
            {
                Button categoryButton = (Button)categoryButtonControl;
                categoryButton.Size = new Size(cardWidth, cardHeight);
                categoryButton.Location = new Point(startX + cardWidth + spacing, startY);
                categoryButton.Text = "🏷️ KATEGORI\n\nAtur Kategori Produk";
                categoryButton.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                categoryButton.BackColor = ColorScheme.Info;
                categoryButton.ForeColor = Color.White;
                categoryButton.TextAlign = ContentAlignment.MiddleCenter;
            }

            Control transactionButtonControl = FindControl(form, "btnTransaksi");
            if (transactionButtonControl != null && transactionButtonControl is Button)
            {
                Button transactionButton = (Button)transactionButtonControl;
                transactionButton.Size = new Size(cardWidth, cardHeight);
                transactionButton.Location = new Point(startX, startY + cardHeight + spacing);
                transactionButton.Text = "💰 TRANSAKSI\n\nProses Penjualan Baru";
                transactionButton.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                transactionButton.BackColor = ColorScheme.Success;
                transactionButton.ForeColor = Color.White;
                transactionButton.TextAlign = ContentAlignment.MiddleCenter;
            }

            Control reportButtonControl = FindControl(form, "btnLaporan");
            if (reportButtonControl != null && reportButtonControl is Button)
            {
                Button reportButton = (Button)reportButtonControl;
                reportButton.Size = new Size(cardWidth, cardHeight);
                reportButton.Location = new Point(startX + cardWidth + spacing, startY + cardHeight + spacing);
                reportButton.Text = "📊 LAPORAN\n\nLihat Statistik & Cetak";
                reportButton.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                reportButton.BackColor = ColorScheme.PrimaryLight;
                reportButton.ForeColor = Color.White;
                reportButton.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        public static void ApplyTransactionLayout(Form form)
        {
            InitializeForm(form);
            form.Size = new Size(1150, 750);

            Panel topPanel = new Panel
            {
                Size = new Size(form.ClientSize.Width, 70),
                Location = new Point(0, 0),
                BackColor = ColorScheme.Surface,
                Dock = DockStyle.Top
            };
            topPanel.Paint += (sender, e) =>
            {
                e.Graphics.DrawLine(new Pen(ColorScheme.Primary, 3),
                    0, topPanel.Height - 3, topPanel.Width, topPanel.Height - 3);
            };
            form.Controls.Add(topPanel);

            Control title = FindControl(form, "label1");
            if (title != null)
            {
                title.Parent = topPanel;
                title.Text = "🛒 TRANSAKSI PENJUALAN";
                title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                title.ForeColor = ColorScheme.Primary;
                title.AutoSize = true;
                title.Location = new Point(40, 20);
            }

            Panel leftPanel = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(380, form.ClientSize.Height - 110),
                BackColor = ColorScheme.Surface,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            leftPanel.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, e.ClipRectangle,
                    ColorScheme.BorderLight, ButtonBorderStyle.Solid);
            };
            form.Controls.Add(leftPanel);

            Label sectionTitle = new Label
            {
                Text = "📝 Input Item",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ColorScheme.Primary,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            leftPanel.Controls.Add(sectionTitle);

            int inputY = 70;
            int labelGap = 35;

            Control productLabel = FindControl(form, "label3");
            Control productCombo = FindControl(form, "cbMenu");
            if (productLabel != null)
            {
                productLabel.Parent = leftPanel;
                productLabel.Text = "🍔 Pilih Menu";
                productLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                productLabel.Location = new Point(20, inputY);
                productLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (productCombo != null)
            {
                productCombo.Parent = leftPanel;
                productCombo.Location = new Point(20, inputY + 25);
                productCombo.Width = 340;
                inputY += labelGap + 30;
            }

            Control priceLabel = FindControl(form, "label2");
            Control priceTextBox = FindControl(form, "txtHarga");
            if (priceLabel != null)
            {
                priceLabel.Parent = leftPanel;
                priceLabel.Text = "💵 Harga Satuan";
                priceLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                priceLabel.Location = new Point(20, inputY);
                priceLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (priceTextBox != null)
            {
                priceTextBox.Parent = leftPanel;
                priceTextBox.Location = new Point(20, inputY + 25);
                priceTextBox.Width = 340;
                inputY += labelGap + 30;
            }

            Control quantityLabel = FindControl(form, "label4");
            Control quantityTextBox = FindControl(form, "txtJumlah");
            if (quantityLabel != null)
            {
                quantityLabel.Parent = leftPanel;
                quantityLabel.Text = "🔢 Jumlah";
                quantityLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                quantityLabel.Location = new Point(20, inputY);
                quantityLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (quantityTextBox != null)
            {
                quantityTextBox.Parent = leftPanel;
                quantityTextBox.Location = new Point(20, inputY + 25);
                quantityTextBox.Width = 340;
                inputY += labelGap + 40;
            }

            Control addButton = FindControl(form, "btnTambah");
            if (addButton != null)
            {
                addButton.Parent = leftPanel;
                addButton.Text = "➕ TAMBAH KE KERANJANG";
                addButton.Width = 340;
                addButton.Height = 50;
                addButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                addButton.BackColor = ColorScheme.Success;
                addButton.ForeColor = Color.White;
                addButton.Location = new Point(20, inputY);
            }

            Panel rightPanel = new Panel
            {
                Location = new Point(420, 90),
                Size = new Size(form.ClientSize.Width - 440, form.ClientSize.Height - 110),
                BackColor = ColorScheme.Background,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            form.Controls.Add(rightPanel);

            Label cartTitle = new Label
            {
                Text = "🛒 Keranjang Belanja",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ColorScheme.Primary,
                AutoSize = true,
                Location = new Point(10, 0)
            };
            rightPanel.Controls.Add(cartTitle);

            Control grid = FindControl(form, "dgvKeranjang");
            if (grid != null)
            {
                grid.Parent = rightPanel;
                grid.Location = new Point(10, 40);
                grid.Width = rightPanel.Width - 20;
                grid.Height = rightPanel.Height - 140;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }

            Panel footerPanel = new Panel
            {
                Size = new Size(rightPanel.Width - 20, 80),
                Location = new Point(10, rightPanel.Height - 90),
                BackColor = ColorScheme.Surface,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            footerPanel.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, e.ClipRectangle,
                    ColorScheme.Primary, 2, ButtonBorderStyle.Solid,
                    ColorScheme.Primary, 2, ButtonBorderStyle.Solid,
                    ColorScheme.Primary, 2, ButtonBorderStyle.Solid,
                    ColorScheme.Primary, 2, ButtonBorderStyle.Solid);
            };
            rightPanel.Controls.Add(footerPanel);

            Label totalLabel = new Label
            {
                Text = "💰 TOTAL PEMBAYARAN:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ColorScheme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            footerPanel.Controls.Add(totalLabel);

            Control totalValue = FindControl(form, "lblTotalBayar");
            if (totalValue != null)
            {
                totalValue.Parent = footerPanel;
                totalValue.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                totalValue.ForeColor = ColorScheme.Primary;
                totalValue.AutoSize = true;
                totalValue.Location = new Point(20, 40);
            }

            Control saveButton = FindControl(form, "btnSimpan");
            if (saveButton != null)
            {
                saveButton.Parent = footerPanel;
                saveButton.Text = "💾 SIMPAN TRANSAKSI";
                saveButton.Width = 220;
                saveButton.Height = 60;
                saveButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                saveButton.BackColor = ColorScheme.Primary;
                saveButton.ForeColor = ColorScheme.Background;
                saveButton.Location = new Point(footerPanel.Width - 240, 10);
                saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            }
        }

        public static void ApplyMenuLayout(Form form)
        {
            InitializeForm(form);
            form.Size = new Size(1150, 800);

            Panel topBar = new Panel
            {
                Size = new Size(form.ClientSize.Width, 70),
                Location = new Point(0, 0),
                BackColor = ColorScheme.Surface,
                Dock = DockStyle.Top
            };
            topBar.Paint += (sender, e) =>
            {
                e.Graphics.DrawLine(new Pen(ColorScheme.Warning, 3),
                    0, topBar.Height - 3, topBar.Width, topBar.Height - 3);
            };
            form.Controls.Add(topBar);

            Control title = FindControl(form, "label1");
            if (title != null)
            {
                title.Parent = topBar;
                title.Text = "🍕 MASTER DATA MENU";
                title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                title.ForeColor = ColorScheme.Warning;
                title.AutoSize = true;
                title.Location = new Point(40, 22);
            }

            Panel formPanel = new Panel
            {
                Location = new Point(30, 100),
                Size = new Size(form.ClientSize.Width - 60, 200),
                BackColor = ColorScheme.Surface,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            formPanel.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, e.ClipRectangle,
                    ColorScheme.BorderLight, ButtonBorderStyle.Solid);
            };
            form.Controls.Add(formPanel);

            Label formTitle = new Label
            {
                Text = "📋 Form Input Menu",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = ColorScheme.Primary,
                AutoSize = true,
                Location = new Point(25, 15)
            };
            formPanel.Controls.Add(formTitle);

            int col1 = 30;
            int col2 = 300;
            int col3 = 570;
            int col4 = 840;
            int row1 = 60;
            int row2 = 125;

            Control nameLabel = FindControl(form, "label3");
            Control nameTextBox = FindControl(form, "txtNama");
            if (nameLabel != null)
            {
                nameLabel.Parent = formPanel;
                nameLabel.Text = "📝 Nama Menu";
                nameLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                nameLabel.Location = new Point(col1, row1);
                nameLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (nameTextBox != null)
            {
                nameTextBox.Parent = formPanel;
                nameTextBox.Location = new Point(col2, row1);
                nameTextBox.Width = 240;
                nameTextBox.Height = 30;
            }

            Control categoryLabel = FindControl(form, "label5");
            Control categoryCombo = FindControl(form, "cbKategori");
            if (categoryLabel != null)
            {
                categoryLabel.Parent = formPanel;
                categoryLabel.Text = "🏷️ Kategori";
                categoryLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                categoryLabel.Location = new Point(col3, row1);
                categoryLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (categoryCombo != null)
            {
                categoryCombo.Parent = formPanel;
                categoryCombo.Location = new Point(col4, row1);
                categoryCombo.Width = 240;
            }

            Control priceLabel = FindControl(form, "label2");
            Control priceTextBox = FindControl(form, "txtHarga");
            if (priceLabel != null)
            {
                priceLabel.Parent = formPanel;
                priceLabel.Text = "💰 Harga";
                priceLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                priceLabel.Location = new Point(col1, row2);
                priceLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (priceTextBox != null)
            {
                priceTextBox.Parent = formPanel;
                priceTextBox.Location = new Point(col2, row2);
                priceTextBox.Width = 240;
                priceTextBox.Height = 30;
            }

            Control stockLabel = FindControl(form, "label4");
            Control stockTextBox = FindControl(form, "txtStok");
            if (stockLabel != null)
            {
                stockLabel.Parent = formPanel;
                stockLabel.Text = "📦 Stok";
                stockLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                stockLabel.Location = new Point(col3, row2);
                stockLabel.ForeColor = ColorScheme.TextPrimary;
            }
            if (stockTextBox != null)
            {
                stockTextBox.Parent = formPanel;
                stockTextBox.Location = new Point(col4, row2);
                stockTextBox.Width = 240;
                stockTextBox.Height = 30;
            }

            Panel actionPanel = new Panel
            {
                Location = new Point(30, 320),
                Size = new Size(form.ClientSize.Width - 60, 70),
                BackColor = ColorScheme.Background,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            form.Controls.Add(actionPanel);

            int btnWidth = 160;
            int btnGap = 20;
            int btnStartX = (actionPanel.Width - (btnWidth * 4 + btnGap * 3)) / 2;

            Control addButton = FindControl(form, "btnTambah");
            if (addButton != null)
            {
                addButton.Parent = actionPanel;
                addButton.Text = "✅ Tambah";
                addButton.Size = new Size(btnWidth, 50);
                addButton.Location = new Point(btnStartX, 10);
                addButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                addButton.BackColor = ColorScheme.Success;
                addButton.ForeColor = Color.White;
            }

            Control editButton = FindControl(form, "btnEdit");
            if (editButton != null)
            {
                editButton.Parent = actionPanel;
                editButton.Text = "✏️ Update";
                editButton.Size = new Size(btnWidth, 50);
                editButton.Location = new Point(btnStartX + (btnWidth + btnGap), 10);
                editButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                editButton.BackColor = ColorScheme.Warning;
                editButton.ForeColor = Color.White;
            }

            Control deleteButton = FindControl(form, "btnHapus");
            if (deleteButton != null)
            {
                deleteButton.Parent = actionPanel;
                deleteButton.Text = "🗑️ Hapus";
                deleteButton.Size = new Size(btnWidth, 50);
                deleteButton.Location = new Point(btnStartX + (btnWidth + btnGap) * 2, 10);
                deleteButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                deleteButton.BackColor = ColorScheme.Danger;
                deleteButton.ForeColor = Color.White;
            }

            Control refreshButton = FindControl(form, "btnRefresh");
            if (refreshButton != null)
            {
                refreshButton.Parent = actionPanel;
                refreshButton.Text = "🔄 Reset";
                refreshButton.Size = new Size(btnWidth, 50);
                refreshButton.Location = new Point(btnStartX + (btnWidth + btnGap) * 3, 10);
                refreshButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                refreshButton.BackColor = ColorScheme.Info;
                refreshButton.ForeColor = Color.White;
            }

            Control grid = FindControl(form, "dataGridView1");
            if (grid != null)
            {
                grid.Location = new Point(30, 410);
                grid.Width = form.ClientSize.Width - 60;
                grid.Height = form.ClientSize.Height - 450;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        public static void ApplyCategoryLayout(Form form)
        {
            InitializeForm(form);
            form.Size = new Size(1000, 700);

            Panel topBar = new Panel
            {
                Size = new Size(form.ClientSize.Width, 70),
                Location = new Point(0, 0),
                BackColor = ColorScheme.Surface,
                Dock = DockStyle.Top
            };
            topBar.Paint += (sender, e) =>
            {
                e.Graphics.DrawLine(new Pen(ColorScheme.Info, 3),
                    0, topBar.Height - 3, topBar.Width, topBar.Height - 3);
            };
            form.Controls.Add(topBar);

            Control title = FindControl(form, "label1");
            if (title != null)
            {
                title.Parent = topBar;
                title.Text = "🏷️ MASTER KATEGORI";
                title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                title.ForeColor = ColorScheme.Info;
                title.AutoSize = true;
                title.Location = new Point(40, 22);
            }

            Panel inputBar = new Panel
            {
                Location = new Point(30, 100),
                Size = new Size(form.ClientSize.Width - 60, 80),
                BackColor = ColorScheme.Surface,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            inputBar.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, e.ClipRectangle,
                    ColorScheme.BorderLight, ButtonBorderStyle.Solid);
            };
            form.Controls.Add(inputBar);

            Control nameLabel = FindControl(form, "label3");
            if (nameLabel != null)
            {
                nameLabel.Parent = inputBar;
                nameLabel.Text = "📝 Nama:";
                nameLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                nameLabel.ForeColor = ColorScheme.TextPrimary;
                nameLabel.AutoSize = true;
                nameLabel.Location = new Point(25, 28);
            }

            Control nameTextBox = FindControl(form, "txtNama");
            if (nameTextBox != null)
            {
                nameTextBox.Parent = inputBar;
                nameTextBox.Location = new Point(120, 25);
                nameTextBox.Width = 450;
                nameTextBox.Height = 35;
            }

            Control saveButton = FindControl(form, "btnSimpan");
            if (saveButton != null)
            {
                saveButton.Parent = inputBar;
                saveButton.Text = "💾 Simpan";
                saveButton.Width = 140;
                saveButton.Height = 35;
                saveButton.Location = new Point(590, 25);
                saveButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                saveButton.BackColor = ColorScheme.Primary;
                saveButton.ForeColor = Color.White;
            }

            Control deleteButton = FindControl(form, "btnHapus");
            if (deleteButton != null)
            {
                deleteButton.Parent = inputBar;
                deleteButton.Text = "🗑️ Hapus";
                deleteButton.Width = 140;
                deleteButton.Height = 35;
                deleteButton.Location = new Point(750, 25);
                deleteButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                deleteButton.BackColor = ColorScheme.Danger;
                deleteButton.ForeColor = Color.White;
            }

            Control grid = FindControl(form, "dataGridView1");
            if (grid != null)
            {
                grid.Location = new Point(30, 200);
                grid.Width = form.ClientSize.Width - 60;
                grid.Height = form.ClientSize.Height - 240;
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        public static void ApplyReportLayout(Form form)
        {
            InitializeForm(form);
            form.Size = new Size(1200, 800);

            Panel topBar = new Panel
            {
                Size = new Size(form.ClientSize.Width, 70),
                Location = new Point(0, 0),
                BackColor = ColorScheme.Surface,
                Dock = DockStyle.Top
            };
            topBar.Paint += (sender, e) =>
            {
                e.Graphics.DrawLine(new Pen(ColorScheme.PrimaryLight, 3),
                    0, topBar.Height - 3, topBar.Width, topBar.Height - 3);
            };
            form.Controls.Add(topBar);

            Label title = new Label
            {
                Text = "📊 LAPORAN PENJUALAN",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ColorScheme.PrimaryLight,
                AutoSize = true,
                Location = new Point(40, 22)
            };
            topBar.Controls.Add(title);

            // Hide old title label if exists
            Control oldTitle = FindControl(form, "label1");
            if (oldTitle != null)
            {
                oldTitle.Visible = false;
            }

            // Adjust position of filter controls (assuming they might be too high up)
            // Just ensuring they are below the top bar (70px)
            foreach (Control ctrl in form.Controls)
            {
                if (ctrl != topBar && ctrl.Location.Y < 80)
                {
                    ctrl.Top += 20; // Nudge down slightly if overlapping
                }
            }
        }



        private static Control FindControl(Form form, string name)
        {
            Control[] matches = form.Controls.Find(name, true);
            return matches.Length > 0 ? matches[0] : null;
        }
    }
}
