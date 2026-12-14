using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Bai3_QuanLyDongTien
{
    public enum CheDo { Nop, Rut, ThongKe }

    public partial class BangKeCacLoaiTien : Form
    {
        public static readonly long[] MenhGia =
            { 500000, 200000, 100000, 50000, 20000, 10000, 5000, 2000, 1000 };

        private readonly long tongTien;

        // Số tờ từng mệnh giá trả về cho form chính
        public long[] KetQua { get; private set; } = new long[9];

        // soTo: số tờ điền sẵn (dùng cho Rút tiền và Thống kê)
        public BangKeCacLoaiTien(long tongTien, CheDo cheDo, long[]? soTo = null)
        {
            InitializeComponent();
            this.tongTien = tongTien;
            txtTongTien.Text = DinhDang(tongTien);

            dgvBangKe.Columns.Add("MenhGia", "Mệnh giá");
            dgvBangKe.Columns.Add("SoTo", "Số tờ");
            dgvBangKe.Columns.Add("ThanhTien", "Thành Tiền");
            dgvBangKe.AllowUserToAddRows = false;
            dgvBangKe.AllowUserToDeleteRows = false;
            dgvBangKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangKe.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvBangKe.Columns["MenhGia"]!.ReadOnly = true;
            dgvBangKe.Columns["ThanhTien"]!.ReadOnly = true;
            dgvBangKe.Columns["SoTo"]!.ReadOnly = cheDo != CheDo.Nop;

            for (int i = 0; i < MenhGia.Length; i++)
            {
                long so = soTo?[i] ?? 0;
                if (cheDo == CheDo.Nop && MenhGia[i] > tongTien) continue;  // mệnh giá quá lớn
                if (cheDo == CheDo.Rut && so == 0) continue;                // không dùng tới

                int dong = dgvBangKe.Rows.Add(MenhGia[i] + "VND", so.ToString(), "0");
                dgvBangKe.Rows[dong].Tag = i;
            }

            // Tính lại ngay khi đang gõ
            dgvBangKe.EditingControlShowing += (s, e) =>
            {
                e.Control.TextChanged -= OSoTo_TextChanged;
                e.Control.TextChanged += OSoTo_TextChanged;
            };
            dgvBangKe.CellEndEdit += (s, e) => TinhTong();
            btnLuu.Click += (s, e) =>
            {
                dgvBangKe.EndEdit();
                TinhTong();
                DialogResult = DialogResult.OK;
            };

            TinhTong();
            if (cheDo == CheDo.ThongKe) btnLuu.Enabled = false;
        }

        private static string DinhDang(long so) => so.ToString("N0", CultureInfo.InvariantCulture);

        private void OSoTo_TextChanged(object? sender, EventArgs e) => TinhTong();

        private void TinhTong()
        {
            long tong = 0;
            KetQua = new long[9];

            foreach (DataGridViewRow row in dgvBangKe.Rows)
            {
                int i = (int)row.Tag!;
                bool dangGo = dgvBangKe.IsCurrentCellInEditMode && dgvBangKe.EditingControl != null
                    && dgvBangKe.CurrentCell!.RowIndex == row.Index;
                string chu = dangGo
                    ? dgvBangKe.EditingControl!.Text
                    : row.Cells["SoTo"].Value?.ToString() ?? "";

                if (!int.TryParse(chu, NumberStyles.None, CultureInfo.InvariantCulture, out int so))
                    so = 0;

                KetQua[i] = so;
                row.Cells["ThanhTien"].Value = (so * MenhGia[i]).ToString();
                tong += so * MenhGia[i];
            }

            txtTongCong.Text = DinhDang(tong);
            // Vượt quá: đỏ, chưa đủ: xanh, vừa đủ: đen
            txtTongCong.ForeColor = tong > tongTien ? Color.Red
                : tong < tongTien ? Color.Green : Color.Black;
            btnLuu.Enabled = tong == tongTien;
        }
    }
}
