using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Exam_HoTen.Models;

namespace Exam_HoTen
{
    public partial class QTTour : System.Web.UI.Page
    {
        private readonly TourDAO _tourDao = new TourDAO();
        private readonly DiaDiemDAO _diaDiemDao = new DiaDiemDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDiaDiem();
                BindGrid();
            }
        }

        private void BindDiaDiem()
        {
            var ds = _diaDiemDao.getAll();
            ddlDiaDiem.DataSource = ds;
            ddlDiaDiem.DataTextField = "TenDiaDiem";
            ddlDiaDiem.DataValueField = "MDD";
            ddlDiaDiem.DataBind();

            ddlDiaDiem.Items.Insert(0, new ListItem("-- Tất cả địa điểm --", "0"));
        }

        private void BindGrid()
        {
            lblThongBao.Text = string.Empty;

            var keyword = (txtTenTour.Text ?? string.Empty).Trim();
            int mdd;
            if (!int.TryParse(Convert.ToString(ddlDiaDiem.SelectedValue ?? "0"), out mdd)) mdd = 0;

            var data = _tourDao.getAll();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                data = data.Where(t => !string.IsNullOrEmpty(t.TenTour) && t.TenTour.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }

            if (mdd > 0)
            {
                data = data.Where(t => t.MDD == mdd).ToList();
            }

            gvTour.DataSource = data;
            gvTour.DataBind();

            if (data == null || data.Count == 0)
            {
                lblThongBao.Text = "Không có tour thỏa điều kiện";
            }
        }

        protected void btTraCuu_Click(object sender, EventArgs e)
        {
            gvTour.PageIndex = 0;
            gvTour.EditIndex = -1;
            BindGrid();
        }

        protected void gvTour_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTour.PageIndex = e.NewPageIndex;
            gvTour.EditIndex = -1;
            BindGrid();
        }

        protected void gvTour_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTour.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvTour_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTour.EditIndex = -1;
            BindGrid();
        }

        protected void gvTour_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblThongBao.Text = string.Empty;

            var maTour = Convert.ToInt32(gvTour.DataKeys[e.RowIndex].Value);
            var row = gvTour.Rows[e.RowIndex];

            var txtDonGia = row.FindControl("txtDonGia") as TextBox;
            var txtSoNgay = row.FindControl("txtSoNgay") as TextBox;

            int donGia;
            if (!int.TryParse((txtDonGia != null ? txtDonGia.Text : string.Empty).Replace(",", "").Replace(".", ""), out donGia) || donGia <= 0)
            {
                lblThongBao.Text = "Đơn giá không hợp lệ";
                return;
            }

            int soNgay;
            if (!int.TryParse(txtSoNgay != null ? txtSoNgay.Text : string.Empty, out soNgay) || soNgay <= 0)
            {
                lblThongBao.Text = "Số ngày phải > 0";
                return;
            }

            var ok = _tourDao.Update(new Tour
            {
                MaTour = maTour,
                Dongia = donGia,
                SoNgay = soNgay
            });

            if (ok <= 0)
            {
                lblThongBao.Text = "Cập nhật thất bại";
                return;
            }

            gvTour.EditIndex = -1;
            BindGrid();
        }

        protected void gvTour_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lblThongBao.Text = string.Empty;

            var maTour = Convert.ToInt32(gvTour.DataKeys[e.RowIndex].Value);
            var ok = _tourDao.Delete(new Tour { MaTour = maTour });

            if (ok <= 0)
            {
                lblThongBao.Text = "Xóa thất bại";
            }

            gvTour.EditIndex = -1;
            BindGrid();
        }
    }
}