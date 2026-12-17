using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;
using Font = System.Drawing.Font;

namespace ResponsiJunpro
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblJudul = new Label();
            lblNama = new Label();
            lblFitur = new Label();
            lblProyek = new Label();
            tbNama = new TextBox();
            tbFitur = new TextBox();
            cbProyek = new ComboBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            //
            // lblJudul
            //
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblJudul.Location = new Point(250, 15);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(200, 37);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Data Developer";
            //
            // lblNama
            //
            lblNama.AutoSize = true;
            lblNama.Location = new Point(30, 75);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(49, 20);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama";
            //
            // lblFitur
            //
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(30, 115);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(95, 20);
            lblFitur.TabIndex = 2;
            lblFitur.Text = "Fitur Selesai";
            //
            // lblProyek
            //
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(30, 155);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(54, 20);
            lblProyek.TabIndex = 3;
            lblProyek.Text = "Proyek";
            //
            // tbNama
            //
            tbNama.Location = new Point(140, 72);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(200, 27);
            tbNama.TabIndex = 4;
            //
            // tbFitur
            //
            tbFitur.Location = new Point(140, 112);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(200, 27);
            tbFitur.TabIndex = 5;
            //
            // cbProyek
            //
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(140, 152);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(200, 28);
            cbProyek.TabIndex = 6;
            //
            // btnInsert
            //
            btnInsert.Location = new Point(380, 72);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(100, 50);
            btnInsert.TabIndex = 7;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            //
            // btnUpdate
            //
            btnUpdate.Location = new Point(490, 72);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 50);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(600, 72);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 50);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // btnLoad
            //
            btnLoad.Location = new Point(600, 140);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 40);
            btnLoad.TabIndex = 10;
            btnLoad.Text = "Load Data";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            //
            // dgvData
            //
            dgvData.AllowUserToAddRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(30, 200);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 51;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(670, 260);
            dgvData.TabIndex = 11;
            dgvData.CellClick += dgvData_CellClick;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(730, 490);
            Controls.Add(lblJudul);
            Controls.Add(lblNama);
            Controls.Add(lblFitur);
            Controls.Add(lblProyek);
            Controls.Add(tbNama);
            Controls.Add(tbFitur);
            Controls.Add(cbProyek);
            Controls.Add(btnInsert);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnLoad);
            Controls.Add(dgvData);
            Name = "Form1";
            Text = "Responsi Junior Project";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblNama;
        private Label lblFitur;
        private Label lblProyek;
        private TextBox tbNama;
        private TextBox tbFitur;
        private ComboBox cbProyek;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private DataGridView dgvData;
    }
}
