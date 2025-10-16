namespace Project_Mata_kuliah_Thaskia
{
    partial class FormTransaksi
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
            lbDosendanMk = new Label();
            lbKodeDosen = new Label();
            lbNamaDosen = new Label();
            lbTahunPensiun = new Label();
            txtKodeDosen = new TextBox();
            txtNamaDosen = new TextBox();
            txtTahunPensiun = new TextBox();
            dgvDosendanMataKuliah = new DataGridView();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDosendanMataKuliah).BeginInit();
            SuspendLayout();
            // 
            // lbDosendanMk
            // 
            lbDosendanMk.AutoSize = true;
            lbDosendanMk.BackColor = Color.Ivory;
            lbDosendanMk.Font = new Font("Lucida Calligraphy", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbDosendanMk.Location = new Point(314, 43);
            lbDosendanMk.Name = "lbDosendanMk";
            lbDosendanMk.Size = new Size(319, 28);
            lbDosendanMk.TabIndex = 0;
            lbDosendanMk.Text = "Dosen dan Mata Kuliah";
            // 
            // lbKodeDosen
            // 
            lbKodeDosen.AutoSize = true;
            lbKodeDosen.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbKodeDosen.Location = new Point(73, 130);
            lbKodeDosen.Name = "lbKodeDosen";
            lbKodeDosen.Size = new Size(125, 28);
            lbKodeDosen.TabIndex = 1;
            lbKodeDosen.Text = "Kode Dosen";
            // 
            // lbNamaDosen
            // 
            lbNamaDosen.AutoSize = true;
            lbNamaDosen.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbNamaDosen.Location = new Point(74, 179);
            lbNamaDosen.Name = "lbNamaDosen";
            lbNamaDosen.Size = new Size(133, 28);
            lbNamaDosen.TabIndex = 2;
            lbNamaDosen.Text = "Nama Dosen";
            // 
            // lbTahunPensiun
            // 
            lbTahunPensiun.AutoSize = true;
            lbTahunPensiun.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTahunPensiun.Location = new Point(73, 225);
            lbTahunPensiun.Name = "lbTahunPensiun";
            lbTahunPensiun.Size = new Size(148, 28);
            lbTahunPensiun.TabIndex = 3;
            lbTahunPensiun.Text = "Tahun Pensiun";
            // 
            // txtKodeDosen
            // 
            txtKodeDosen.Location = new Point(263, 130);
            txtKodeDosen.Name = "txtKodeDosen";
            txtKodeDosen.Size = new Size(249, 31);
            txtKodeDosen.TabIndex = 4;
            // 
            // txtNamaDosen
            // 
            txtNamaDosen.Location = new Point(263, 173);
            txtNamaDosen.Name = "txtNamaDosen";
            txtNamaDosen.Size = new Size(249, 31);
            txtNamaDosen.TabIndex = 5;
            // 
            // txtTahunPensiun
            // 
            txtTahunPensiun.Location = new Point(263, 219);
            txtTahunPensiun.Name = "txtTahunPensiun";
            txtTahunPensiun.Size = new Size(249, 31);
            txtTahunPensiun.TabIndex = 6;
            // 
            // dgvDosendanMataKuliah
            // 
            dgvDosendanMataKuliah.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDosendanMataKuliah.Location = new Point(139, 289);
            dgvDosendanMataKuliah.Name = "dgvDosendanMataKuliah";
            dgvDosendanMataKuliah.RowHeadersWidth = 62;
            dgvDosendanMataKuliah.Size = new Size(601, 225);
            dgvDosendanMataKuliah.TabIndex = 7;
            dgvDosendanMataKuliah.CellContentClick += dgvDosendanMataKuliah_CellContentClick;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(692, 148);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(136, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(692, 216);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(131, 34);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormTransaksi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSeaGreen;
            ClientSize = new Size(896, 544);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dgvDosendanMataKuliah);
            Controls.Add(txtTahunPensiun);
            Controls.Add(txtNamaDosen);
            Controls.Add(txtKodeDosen);
            Controls.Add(lbTahunPensiun);
            Controls.Add(lbNamaDosen);
            Controls.Add(lbKodeDosen);
            Controls.Add(lbDosendanMk);
            Name = "FormTransaksi";
            Text = "FormTransaksi";
            ((System.ComponentModel.ISupportInitialize)dgvDosendanMataKuliah).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbDosendanMk;
        private Label lbKodeDosen;
        private Label lbNamaDosen;
        private Label lbTahunPensiun;
        private TextBox txtKodeDosen;
        private TextBox txtNamaDosen;
        private TextBox txtTahunPensiun;
        private DataGridView dgvDosendanMataKuliah;
        private Button btnSave;
        private Button btnCancel;
    }
}