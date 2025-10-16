namespace Project_Mata_kuliah_Thaskia
{
    partial class FormMataKuliah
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
            lbMk = new Label();
            lbKodeMk = new Label();
            lbNamaMk = new Label();
            txtKodeMk = new TextBox();
            txtNamaMk = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lbMk
            // 
            lbMk.AutoSize = true;
            lbMk.BackColor = Color.LightYellow;
            lbMk.Font = new Font("Lucida Calligraphy", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbMk.Location = new Point(316, 55);
            lbMk.Name = "lbMk";
            lbMk.Size = new Size(194, 31);
            lbMk.TabIndex = 0;
            lbMk.Text = "Mata Kuliah";
            lbMk.Click += lbkodeMk_Click;
            // 
            // lbKodeMk
            // 
            lbKodeMk.AutoSize = true;
            lbKodeMk.BackColor = Color.Transparent;
            lbKodeMk.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbKodeMk.Location = new Point(65, 154);
            lbKodeMk.Name = "lbKodeMk";
            lbKodeMk.Size = new Size(192, 28);
            lbKodeMk.TabIndex = 1;
            lbKodeMk.Text = "Kode Mata Kuliah :";
            // 
            // lbNamaMk
            // 
            lbNamaMk.AutoSize = true;
            lbNamaMk.BackColor = Color.Transparent;
            lbNamaMk.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbNamaMk.Location = new Point(65, 203);
            lbNamaMk.Name = "lbNamaMk";
            lbNamaMk.Size = new Size(200, 28);
            lbNamaMk.TabIndex = 2;
            lbNamaMk.Text = "Nama Mata Kuliah :";
            // 
            // txtKodeMk
            // 
            txtKodeMk.Location = new Point(329, 154);
            txtKodeMk.Name = "txtKodeMk";
            txtKodeMk.Size = new Size(207, 31);
            txtKodeMk.TabIndex = 3;
            // 
            // txtNamaMk
            // 
            txtNamaMk.Location = new Point(329, 203);
            txtNamaMk.Name = "txtNamaMk";
            txtNamaMk.Size = new Size(207, 31);
            txtNamaMk.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(415, 316);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(139, 34);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(595, 316);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(131, 34);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormMataKuliah
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSeaGreen;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNamaMk);
            Controls.Add(txtKodeMk);
            Controls.Add(lbNamaMk);
            Controls.Add(lbKodeMk);
            Controls.Add(lbMk);
            Name = "FormMataKuliah";
            Text = "FormMasterData";
            Load += FormMataKuliah_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbMk;
        private Label lbKodeMk;
        private Label lbNamaMk;
        private TextBox txtKodeMk;
        private TextBox txtNamaMk;
        private Button btnSave;
        private Button btnCancel;
    }
}
