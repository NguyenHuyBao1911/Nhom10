using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Bai3_QuanLyDongTien
{
    partial class BangKeCacLoaiTien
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
            lblTongSo = new Label();
            txtTongTien = new TextBox();
            dgvBangKe = new DataGridView();
            btnLuu = new Button();
            lblTong = new Label();
            txtTongCong = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 20F);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(0, 10);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(480, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Bảng kê các loại tiền";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTongSo
            // 
            lblTongSo.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongSo.Location = new Point(12, 68);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(120, 25);
            lblTongSo.TabIndex = 1;
            lblTongSo.Text = "Tổng số tiền:";
            // 
            // txtTongTien
            // 
            txtTongTien.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            txtTongTien.Location = new Point(127, 58);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(168, 32);
            txtTongTien.TabIndex = 2;
            txtTongTien.TextAlign = HorizontalAlignment.Right;
            // 
            // dgvBangKe
            // 
            dgvBangKe.ColumnHeadersHeight = 29;
            dgvBangKe.Location = new Point(20, 105);
            dgvBangKe.Name = "dgvBangKe";
            dgvBangKe.RowHeadersWidth = 51;
            dgvBangKe.Size = new Size(440, 350);
            dgvBangKe.TabIndex = 3;
            // 
            // btnLuu
            // 
            btnLuu.Enabled = false;
            btnLuu.Location = new Point(20, 470);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(140, 35);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu / Cập nhật";
            // 
            // lblTong
            // 
            lblTong.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            lblTong.Location = new Point(190, 475);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(105, 25);
            lblTong.TabIndex = 5;
            lblTong.Text = "Tổng cộng:";
            // 
            // txtTongCong
            // 
            txtTongCong.BackColor = Color.White;
            txtTongCong.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            txtTongCong.Location = new Point(300, 472);
            txtTongCong.Name = "txtTongCong";
            txtTongCong.ReadOnly = true;
            txtTongCong.Size = new Size(160, 32);
            txtTongCong.TabIndex = 6;
            txtTongCong.Text = "0";
            txtTongCong.TextAlign = HorizontalAlignment.Right;
            // 
            // BangKeCacLoaiTien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 520);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTongSo);
            Controls.Add(txtTongTien);
            Controls.Add(dgvBangKe);
            Controls.Add(btnLuu);
            Controls.Add(lblTong);
            Controls.Add(txtTongCong);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BangKeCacLoaiTien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BangKeCacLoaiTien";
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.DataGridView dgvBangKe;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.TextBox txtTongCong;
    }
}
