namespace SlovickovyKviz
{
    partial class FormPridatSlovo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtCesky = new TextBox();
            txtAnglicky = new TextBox();
            btnUlozit = new Button();
            btnZrusit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(59, 61);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 0;
            label1.Text = "Česky:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label2.Location = new Point(274, 61);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 1;
            label2.Text = "Anglicky:";
            // 
            // txtCesky
            // 
            txtCesky.Location = new Point(12, 117);
            txtCesky.Name = "txtCesky";
            txtCesky.Size = new Size(178, 23);
            txtCesky.TabIndex = 2;
            // 
            // txtAnglicky
            // 
            txtAnglicky.Location = new Point(223, 117);
            txtAnglicky.Name = "txtAnglicky";
            txtAnglicky.Size = new Size(205, 23);
            txtAnglicky.TabIndex = 3;
            // 
            // btnUlozit
            // 
            btnUlozit.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnUlozit.Location = new Point(164, 183);
            btnUlozit.Name = "btnUlozit";
            btnUlozit.Size = new Size(111, 47);
            btnUlozit.TabIndex = 4;
            btnUlozit.Text = "Uložit";
            btnUlozit.UseVisualStyleBackColor = true;
            btnUlozit.Click += btnUlozit_Click;
            // 
            // btnZrusit
            // 
            btnZrusit.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnZrusit.Location = new Point(164, 263);
            btnZrusit.Name = "btnZrusit";
            btnZrusit.Size = new Size(111, 47);
            btnZrusit.TabIndex = 5;
            btnZrusit.Text = "Zrušit";
            btnZrusit.UseVisualStyleBackColor = true;
            btnZrusit.Click += btnZrusit_Click;
            // 
            // FormPridatSlovo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 395);
            Controls.Add(btnZrusit);
            Controls.Add(btnUlozit);
            Controls.Add(txtAnglicky);
            Controls.Add(txtCesky);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormPridatSlovo";
            Text = "FormPridatSlovo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCesky;
        private TextBox txtAnglicky;
        private Button btnUlozit;
        private Button btnZrusit;
    }
}