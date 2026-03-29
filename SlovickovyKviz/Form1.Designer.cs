namespace SlovickovyKviz
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            menuPridat = new ToolStripMenuItem();
            menuKonec = new ToolStripMenuItem();
            nápovědaToolStripMenuItem = new ToolStripMenuItem();
            menuOAplikaci = new ToolStripMenuItem();
            lblCeskeSlovo = new Label();
            txtOdpoved = new TextBox();
            btnZkontrolovat = new Button();
            progressBarCas = new ProgressBar();
            timerKviz = new System.Windows.Forms.Timer(components);
            chkNahodne = new CheckBox();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            picVysledek = new PictureBox();
            btnStart = new Button();
            btnZastavit = new Button();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVysledek).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, nápovědaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(444, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { menuPridat, menuKonec });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(57, 20);
            toolStripMenuItem1.Text = "Soubor";
            // 
            // menuPridat
            // 
            menuPridat.Name = "menuPridat";
            menuPridat.ShortcutKeys = Keys.Control | Keys.N;
            menuPridat.Size = new Size(193, 22);
            menuPridat.Text = "Přidat slovíčka";
            menuPridat.Click += menuPridat_Click;
            // 
            // menuKonec
            // 
            menuKonec.Name = "menuKonec";
            menuKonec.Size = new Size(193, 22);
            menuKonec.Text = "Konec";
            menuKonec.Click += menuKonec_Click;
            // 
            // nápovědaToolStripMenuItem
            // 
            nápovědaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuOAplikaci });
            nápovědaToolStripMenuItem.Name = "nápovědaToolStripMenuItem";
            nápovědaToolStripMenuItem.Size = new Size(73, 20);
            nápovědaToolStripMenuItem.Text = "Nápověda";
            // 
            // menuOAplikaci
            // 
            menuOAplikaci.Name = "menuOAplikaci";
            menuOAplikaci.Size = new Size(126, 22);
            menuOAplikaci.Text = "O aplikaci";
            menuOAplikaci.Click += menuOAplikaci_Click;
            // 
            // lblCeskeSlovo
            // 
            lblCeskeSlovo.AutoSize = true;
            lblCeskeSlovo.BackColor = Color.Transparent;
            lblCeskeSlovo.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblCeskeSlovo.Location = new Point(27, 140);
            lblCeskeSlovo.Name = "lblCeskeSlovo";
            lblCeskeSlovo.Size = new Size(66, 30);
            lblCeskeSlovo.TabIndex = 1;
            lblCeskeSlovo.Text = "label1";
            // 
            // txtOdpoved
            // 
            txtOdpoved.Location = new Point(228, 147);
            txtOdpoved.Name = "txtOdpoved";
            txtOdpoved.Size = new Size(171, 23);
            txtOdpoved.TabIndex = 2;
            // 
            // btnZkontrolovat
            // 
            btnZkontrolovat.Location = new Point(27, 261);
            btnZkontrolovat.Name = "btnZkontrolovat";
            btnZkontrolovat.Size = new Size(372, 27);
            btnZkontrolovat.TabIndex = 3;
            btnZkontrolovat.Text = "Zkontrolovat";
            btnZkontrolovat.UseVisualStyleBackColor = true;
            btnZkontrolovat.Click += btnZkontrolovat_Click;
            // 
            // progressBarCas
            // 
            progressBarCas.Location = new Point(27, 80);
            progressBarCas.Maximum = 10000;
            progressBarCas.Name = "progressBarCas";
            progressBarCas.Size = new Size(372, 25);
            progressBarCas.TabIndex = 4;
            // 
            // timerKviz
            // 
            timerKviz.Tick += timerKviz_Tick;
            // 
            // chkNahodne
            // 
            chkNahodne.AutoSize = true;
            chkNahodne.BackColor = Color.Transparent;
            chkNahodne.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkNahodne.Location = new Point(27, 315);
            chkNahodne.Name = "chkNahodne";
            chkNahodne.Size = new Size(142, 25);
            chkNahodne.TabIndex = 5;
            chkNahodne.Text = "Náhodné pořadí";
            chkNahodne.UseVisualStyleBackColor = false;
            chkNahodne.CheckedChanged += chkNahodne_CheckedChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 375);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(444, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(118, 17);
            lblStatus.Text = "toolStripStatusLabel1";
            // 
            // picVysledek
            // 
            picVysledek.Location = new Point(191, 204);
            picVysledek.Name = "picVysledek";
            picVysledek.Size = new Size(30, 30);
            picVysledek.TabIndex = 7;
            picVysledek.TabStop = false;
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnStart.Location = new Point(191, 310);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(107, 36);
            btnStart.TabIndex = 8;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnZastavit
            // 
            btnZastavit.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnZastavit.Location = new Point(304, 310);
            btnZastavit.Name = "btnZastavit";
            btnZastavit.Size = new Size(107, 36);
            btnZastavit.TabIndex = 9;
            btnZastavit.Text = "Stop";
            btnZastavit.UseVisualStyleBackColor = true;
            btnZastavit.Click += btnZastavit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.unnamed;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(444, 397);
            Controls.Add(btnZastavit);
            Controls.Add(btnStart);
            Controls.Add(picVysledek);
            Controls.Add(statusStrip1);
            Controls.Add(chkNahodne);
            Controls.Add(progressBarCas);
            Controls.Add(btnZkontrolovat);
            Controls.Add(txtOdpoved);
            Controls.Add(lblCeskeSlovo);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Překladová hra";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picVysledek).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem menuPridat;
        private ToolStripMenuItem menuKonec;
        private ToolStripMenuItem nápovědaToolStripMenuItem;
        private ToolStripMenuItem menuOAplikaci;
        private Label lblCeskeSlovo;
        private TextBox txtOdpoved;
        private Button btnZkontrolovat;
        private ProgressBar progressBarCas;
        private System.Windows.Forms.Timer timerKviz;
        private CheckBox chkNahodne;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private PictureBox picVysledek;
        private Button btnStart;
        private Button btnZastavit;
    }
}
