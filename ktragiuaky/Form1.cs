using ktragiuaky.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ktragiuaky
{
    public partial class Form1 : Form
    {
        QLDichBenhModel db = new QLDichBenhModel();
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();
        }
        void LoadData()
        {
            // Lấy danh sách địa phương bao gồm cả thông tin Trạng thái
            var listDP = db.DiaPhuongs.Select(p => new {
                MDP = p.MaDP,
                TenDP = p.TenDP,
                CaNhiem = p.SoCaNhiemMoi,
                TrangThai = p.TrangThai.TenTT // Lấy TenTT từ bảng TrangThai
            }).ToList();
            dgvDichBenh.DataSource = listDP;
        }

        void LoadComboBox()
        {
            // Hiển thị tất cả trạng thái vào ComboBox
            var listTT = db.TrangThais.ToList();
            cboTrangThai.DataSource = listTT;
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
            cboTrangThai.SelectedIndex = 0; // Mặc định chọn cái đầu tiên
        }

        private void dgvDichBenh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDichBenh.Rows[e.RowIndex];
                txtMaDP.Text = row.Cells[0].Value.ToString();
                txtTenDP.Text = row.Cells[1].Value.ToString();
                txtSoCa.Text = row.Cells[2].Value.ToString();
                cboTrangThai.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra ràng buộc dữ liệu
                if (string.IsNullOrEmpty(txtMaDP.Text) || string.IsNullOrEmpty(txtTenDP.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }
                if (txtMaDP.Text.Length != 3)
                {
                    MessageBox.Show("Mã địa phương phải đúng 3 ký tự!");
                    return;
                }
                if (int.Parse(txtSoCa.Text) < 0)
                {
                    MessageBox.Show("Số ca nhiễm mới phải >= 0!");
                    return;
                }

                // Tạo đối tượng mới dựa trên Model DiaPhuong
                DiaPhuong dp = new DiaPhuong()
                {
                    MaDP = txtMaDP.Text,
                    TenDP = txtTenDP.Text,
                    SoCaNhiemMoi = int.Parse(txtSoCa.Text),
                    MaTT = (int)cboTrangThai.SelectedValue
                };

                db.DiaPhuongs.Add(dp);
                db.SaveChanges(); // Lưu vào CSDL
                MessageBox.Show("Thêm mới thành công!");
                LoadData();
                ResetForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void ResetForm()
        {
            txtMaDP.Clear(); txtTenDP.Clear(); txtSoCa.Clear();
            cboTrangThai.SelectedIndex = 0;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string id = txtMaDP.Text;
            var dp = db.DiaPhuongs.Find(id);

            if (dp == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương");
                return;
            }

            // Lấy mã trạng thái mới từ ComboBox
            int maTTMoi = (int)cboTrangThai.SelectedValue;

            // Nếu trạng thái thay đổi so với dữ liệu cũ
            if (dp.MaTT != maTTMoi)
            {
                string tenTTCu = dp.TrangThai.TenTT;
                string tenTTMoi = cboTrangThai.Text;
                DialogResult dr = MessageBox.Show($"Địa phương có sự thay đổi từ {tenTTCu} -> {tenTTMoi}?",
                                  "Cảnh báo", MessageBoxButtons.YesNo);
                if (dr == DialogResult.No) return;
            }

            dp.TenDP = txtTenDP.Text;
            dp.SoCaNhiemMoi = int.Parse(txtSoCa.Text);
            dp.MaTT = maTTMoi;

            db.SaveChanges();
            MessageBox.Show("Cập nhật thành công!");
            LoadData();
            ResetForm();
        }
        bool isDescending = true;

        private void sắpXếpTheoSốCaNhiễmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var query = db.DiaPhuongs.AsQueryable();
            if (isDescending)
                dgvDichBenh.DataSource = query.OrderByDescending(p => p.SoCaNhiemMoi).Select(p => new { p.MaDP, p.TenDP, p.SoCaNhiemMoi, TrangThai = p.TrangThai.TenTT }).ToList();
            else
                dgvDichBenh.DataSource = query.OrderBy(p => p.SoCaNhiemMoi).Select(p => new { p.MaDP, p.TenDP, p.SoCaNhiemMoi, TrangThai = p.TrangThai.TenTT }).ToList();

            isDescending = !isDescending; // Đảo chiều cho lần bấm sau
        }

        private void cácĐịaPhươngNhómNguyCơToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvDichBenh.DataSource = db.DiaPhuongs
                .Where(p => p.TrangThai.TenTT != "Bình thường") // Lọc trạng thái khác "Bình thường"
                .Select(p => new { p.MaDP, p.TenDP, p.SoCaNhiemMoi, TrangThai = p.TrangThai.TenTT })
                .ToList();
        }
    }
}
