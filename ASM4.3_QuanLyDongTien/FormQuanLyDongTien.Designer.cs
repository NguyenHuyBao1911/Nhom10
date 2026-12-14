using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Bai3_QuanLyDongTien
{
    partial class FormQuanLyDongTien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblHT = new Label();
            cboHinhThuc = new ComboBox();
            lblMGD = new Label();
            txtMGD = new TextBox();
            lblTien = new Label();
            txtSoTien = new TextBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            btnThem = new Button();
            dgvGiaoDich = new DataGridView();
            lblSoDu = new Label();
            txtSoDu = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 20F);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(1, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(880, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản lý dòng tiền giao dịch";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHT
            // 
            lblHT.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblHT.Location = new Point(15, 103);
            lblHT.Name = "lblHT";
            lblHT.Size = new Size(100, 25);
            lblHT.TabIndex = 1;
            lblHT.Text = "Hình thức:";
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.Location = new Point(125, 100);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(230, 28);
            cboHinhThuc.TabIndex = 2;
            // 
            // lblMGD
            // 
            lblMGD.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblMGD.Location = new Point(15, 148);
            lblMGD.Name = "lblMGD";
            lblMGD.Size = new Size(100, 25);
            lblMGD.TabIndex = 3;
            lblMGD.Text = "MGD:";
            // 
            // txtMGD
            // 
            txtMGD.Location = new Point(125, 145);
            txtMGD.Name = "txtMGD";
            txtMGD.Size = new Size(150, 27);
            txtMGD.TabIndex = 4;
            // 
            // lblTien
            // 
            lblTien.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblTien.Location = new Point(15, 193);
            lblTien.Name = "lblTien";
            lblTien.Size = new Size(100, 25);
            lblTien.TabIndex = 5;
            lblTien.Text = "Số tiền:";
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(125, 190);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(190, 27);
            txtSoTien.TabIndex = 6;
            // 
            // lblGhiChu
            // 
            lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblGhiChu.Location = new Point(15, 238);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(100, 25);
            lblGhiChu.TabIndex = 7;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(125, 235);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(270, 140);
            txtGhiChu.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(125, 395);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 35);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.ColumnHeadersHeight = 29;
            dgvGiaoDich.Location = new Point(420, 100);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.Size = new Size(445, 340);
            dgvGiaoDich.TabIndex = 10;
            // 
            // lblSoDu
            // 
            lblSoDu.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoDu.Location = new Point(600, 458);
            lblSoDu.Name = "lblSoDu";
            lblSoDu.Size = new Size(70, 25);
            lblSoDu.TabIndex = 11;
            lblSoDu.Text = "Số dư:";
            // 
            // txtSoDu
            // 
            txtSoDu.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            txtSoDu.Location = new Point(675, 455);
            txtSoDu.Name = "txtSoDu";
            txtSoDu.ReadOnly = true;
            txtSoDu.Size = new Size(190, 32);
            txtSoDu.TabIndex = 12;
            txtSoDu.Text = "0";
            txtSoDu.TextAlign = HorizontalAlignment.Right;
            // 
            // FormQuanLyDongTien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 500);
            Controls.Add(lblTieuDe);
            Controls.Add(lblHT);
            Controls.Add(cboHinhThuc);
            Controls.Add(lblMGD);
            Controls.Add(txtMGD);
            Controls.Add(lblTien);
            Controls.Add(txtSoTien);
            Controls.Add(lblGhiChu);
            Controls.Add(txtGhiChu);
            Controls.Add(btnThem);
            Controls.Add(dgvGiaoDich);
            Controls.Add(lblSoDu);
            Controls.Add(txtSoDu);
            Name = "FormQuanLyDongTien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý dòng tiền";
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblHT;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.Label lblMGD;
        private System.Windows.Forms.TextBox txtMGD;
        private System.Windows.Forms.Label lblTien;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvGiaoDich;
        private System.Windows.Forms.Label lblSoDu;
        private System.Windows.Forms.TextBox txtSoDu;
    }
}
