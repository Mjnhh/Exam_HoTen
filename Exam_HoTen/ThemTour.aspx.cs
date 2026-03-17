using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Exam_HoTen.Models;

namespace Exam_HoTen
{
    public partial class ThemTour : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDiaDiem();
            }
        }

        private void BindDiaDiem()
        {
            var dao = new DiaDiemDAO();
            var ds = dao.getAll();
            ddlDiaDiem.DataSource = ds;
            ddlDiaDiem.DataTextField = "TenDiaDiem";
            ddlDiaDiem.DataValueField = "MDD";
            ddlDiaDiem.DataBind();
        }

        protected void cvHinh_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = fuHinh != null && fuHinh.HasFile;
        }

        protected void btThem_Click(object sender, EventArgs e)
        {
            lblThongBao.Text = string.Empty;

            if (!Page.IsValid)
            {
                return;
            }

            if (fuHinh == null || !fuHinh.HasFile)
            {
                lblThongBao.Text = "<div class='alert alert-danger'>Hình đại diện không được rỗng</div>";
                return;
            }

            var tenTour = (txtTenTour.Text ?? string.Empty).Trim();
            var chuongTrinh = (txtChuongTrinh.Text ?? string.Empty).Trim();

            int soNgay;
            if (!int.TryParse((txtSoNgay.Text ?? string.Empty).Trim(), out soNgay) || soNgay <= 0)
            {
                lblThongBao.Text = "<div class='alert alert-danger'>Số ngày phải là số >= 1</div>";
                return;
            }

            int donGia;
            if (!int.TryParse((txtDonGia.Text ?? string.Empty).Trim().Replace(",", "").Replace(".", ""), out donGia) || donGia < 0)
            {
                lblThongBao.Text = "<div class='alert alert-danger'>Đơn giá phải là số >= 0</div>";
                return;
            }

            int mdd;
            if (!int.TryParse(Convert.ToString(ddlDiaDiem.SelectedValue ?? "0"), out mdd)) mdd = 0;

            var fileName = Path.GetFileName(fuHinh.FileName);
            if (string.IsNullOrWhiteSpace(fileName))
            {
                lblThongBao.Text = "<div class='alert alert-danger'>Hình đại diện không được rỗng</div>";
                return;
            }

            var saveFolder = Server.MapPath("~/Hinh_Tour/");
            if (!Directory.Exists(saveFolder)) Directory.CreateDirectory(saveFolder);

            var savePath = Path.Combine(saveFolder, fileName);
            if (File.Exists(savePath))
            {
                var baseName = Path.GetFileNameWithoutExtension(fileName);
                var ext = Path.GetExtension(fileName);
                fileName = baseName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ext;
                savePath = Path.Combine(saveFolder, fileName);
            }

            try
            {
                fuHinh.SaveAs(savePath);

                var dao = new TourDAO();
                var ok = dao.Insert(new Tour
                {
                    TenTour = tenTour,
                    ChuongTrinh = chuongTrinh,
                    SoNgay = soNgay,
                    Dongia = donGia,
                    MDD = mdd,
                    Hinh = fileName
                });

                if (ok > 0)
                {
                    lblThongBao.Text = "<div class='alert alert-success'>Thêm mới thành công</div>";
                    txtTenTour.Text = string.Empty;
                    txtChuongTrinh.Text = string.Empty;
                    txtSoNgay.Text = string.Empty;
                    txtDonGia.Text = string.Empty;
                }
                else
                {
                    lblThongBao.Text = "<div class='alert alert-danger'>Thêm mới thất bại</div>";
                }
            }
            catch
            {
                lblThongBao.Text = "<div class='alert alert-danger'>Thêm mới thất bại</div>";
            }
        }
    }
}