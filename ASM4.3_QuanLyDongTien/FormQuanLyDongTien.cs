using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai3_QuanLyDongTien
{
    public partial class FormQuanLyDongTien : Form
    {
        private const long ToiDa = 1_000_000_000;   // tối đa 1 tỷ mỗi giao dịch

        private readonly long[] khoTien = new long[9];   // số tờ đang có
        private readonly List<(string Ma, bool LaNop, long SoTien, string GhiChu)> ds = new();

        private long SoDu => khoTien.Select((so, i) => so * BangKeCacLoaiTien.MenhGia[i]).Sum();

        public FormQuanLyDongTien()
        {
            InitializeComponent();
            TaoMenu();

            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
            cboHinhThuc.SelectedIndex = 0;

            dgvGiaoDich.Columns.Add("STT", "STT");
            dgvGiaoDich.Columns.Add("MaGD", "Mã GD");
            dgvGiaoDich.Columns.Add("SoTien", "Số tiền");
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            txtSoTien.MaxLength = 13;
            txtSoTien.TextChanged += txtSoTien_TextChanged;
            btnThem.Click += btnThem_Click;
        }

        private void TaoMenu()
        {
            var menu = new MenuStrip();
            var thongKe = new ToolStripMenuItem("Thống kê");
            var bangKe = new ToolStripMenuItem("Bảng kê các loại tiền")
            { ShortcutKeys = Keys.F1 };
            bangKe.Click += (s, e) =>
            {
                using var f = new BangKeCacLoaiTien(SoDu, CheDo.ThongKe, khoTien);
                f.ShowDialog(this);
            };
            thongKe.DropDownItems.Add(bangKe);
            menu.Items.Add(thongKe);
            Controls.Add(menu);
            MainMenuStrip = menu;
        }

        private static string DinhDang(long so) => so.ToString("N0", CultureInfo.InvariantCulture);

        // Tự động định dạng tiền: 1460000 -> 1,460,000
        private void txtSoTien_TextChanged(object? sender, EventArgs e)
        {
            string chuSo = new string(txtSoTien.Text.Where(char.IsAsciiDigit).ToArray());
            string moi = long.TryParse(chuSo, out long so) ? DinhDang(so) : "";
            if (txtSoTien.Text != moi)
            {
                txtSoTien.Text = moi;
                txtSoTien.SelectionStart = moi.Length;
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            string ma = txtMGD.Text.Trim();
            bool laNop = cboHinhThuc.SelectedIndex == 0;

            if (ma == "" || txtSoTien.Text == "") { BaoLoi("MGD và Số tiền không được để trống!"); return; }
            if (ds.Any(x => x.Ma.Equals(ma, StringComparison.OrdinalIgnoreCase))) { BaoLoi("Mã giao dịch đã tồn tại!"); return; }

            long soTien = long.Parse(txtSoTien.Text.Replace(",", ""));
            if (soTien <= 0 || soTien % 1000 != 0) { BaoLoi("Số tiền phải là bội số của 1000!"); return; }
            if (soTien > ToiDa) { BaoLoi("Mỗi giao dịch tối đa 1,000,000,000!"); return; }

            long[]? canRut = null;
            if (!laNop)
            {
                if (soTien > SoDu) { BaoLoi("Không đủ tiền!"); return; }
                canRut = TimCachRut(soTien);
                if (canRut == null) { BaoLoi("Các mệnh giá hiện có không đáp ứng được số tiền rút!"); return; }
            }

            using var f = new BangKeCacLoaiTien(soTien, laNop ? CheDo.Nop : CheDo.Rut, canRut);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            for (int i = 0; i < khoTien.Length; i++)
                khoTien[i] += laNop ? f.KetQua[i] : -f.KetQua[i];

            ds.Add((ma, laNop, soTien, txtGhiChu.Text));
            dgvGiaoDich.Rows.Add(ds.Count, ma, DinhDang(soTien));
            txtSoDu.Text = DinhDang(SoDu);

            MessageBox.Show("Giao dịch thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMGD.Clear();
            txtSoTien.Clear();
            txtGhiChu.Clear();
            txtMGD.Focus();
        }

        // Tìm số tờ mỗi mệnh giá để ghép đúng số tiền (quy hoạch động, ít tờ nhất).
        // Trả về null nếu không ghép được.
        private long[]? TimCachRut(long soTien)
        {
            int n = (int)(soTien / 1000);

            // Chia số tờ thành các gói 1, 2, 4, 8... để tính nhanh
            var goi = new List<(int Loai, int SoTo, int GiaTri)>();
            for (int i = 0; i < khoTien.Length; i++)
            {
                long conLai = Math.Min(khoTien[i], soTien / BangKeCacLoaiTien.MenhGia[i]);
                for (long k = 1; conLai > 0; k *= 2)
                {
                    long lay = Math.Min(k, conLai);
                    goi.Add((i, (int)lay, (int)(lay * BangKeCacLoaiTien.MenhGia[i] / 1000)));
                    conLai -= lay;
                }
            }

            var itTo = new int[n + 1];
            Array.Fill(itTo, int.MaxValue);
            itTo[0] = 0;
            var chon = new BitArray[goi.Count];

            for (int p = 0; p < goi.Count; p++)
            {
                chon[p] = new BitArray(n + 1);
                var g = goi[p];
                for (int s = n; s >= g.GiaTri; s--)
                {
                    int truoc = itTo[s - g.GiaTri];
                    if (truoc != int.MaxValue && truoc + g.SoTo < itTo[s])
                    {
                        itTo[s] = truoc + g.SoTo;
                        chon[p][s] = true;
                    }
                }
            }

            if (itTo[n] == int.MaxValue) return null;

            var ketQua = new long[9];
            for (int p = goi.Count - 1, s = n; p >= 0; p--)
            {
                if (!chon[p][s]) continue;
                ketQua[goi[p].Loai] += goi[p].SoTo;
                s -= goi[p].GiaTri;
            }
            return ketQua;
        }

        private void BaoLoi(string noiDung) =>
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
