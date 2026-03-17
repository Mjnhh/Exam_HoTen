<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ThemTour.aspx.cs" Inherits="Exam_HoTen.ThemTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <div class="card">
        <div class="card-header bg-dark text-white font-weight-bold">THÊM MỚI TOUR</div>
        <div class="card-body">
            <asp:Label ID="lblThongBao" runat="server" EnableViewState="false"></asp:Label>

            <asp:ValidationSummary ID="vs1" runat="server" CssClass="alert alert-danger" DisplayMode="BulletList" />

            <div class="form-group">
                <label class="font-weight-bold">Địa điểm</label>
                <asp:DropDownList ID="ddlDiaDiem" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            <div class="form-group">
                <label class="font-weight-bold">Tên tour</label>
                <asp:TextBox ID="txtTenTour" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTenTour" runat="server" ControlToValidate="txtTenTour" ErrorMessage="Tên tour không được rỗng" CssClass="text-danger" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label class="font-weight-bold">Chương trình</label>
                <asp:TextBox ID="txtChuongTrinh" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
            </div>

            <div class="form-row">
                <div class="form-group col-md-6">
                    <label class="font-weight-bold">Số ngày</label>
                    <asp:TextBox ID="txtSoNgay" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvSoNgay" runat="server" ControlToValidate="txtSoNgay" ErrorMessage="Số ngày không được rỗng" CssClass="text-danger" Display="Dynamic" />
                    <asp:RangeValidator ID="rvSoNgay" runat="server" ControlToValidate="txtSoNgay" Type="Integer" MinimumValue="1" MaximumValue="365" ErrorMessage="Số ngày phải là số >= 1" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="form-group col-md-6">
                    <label class="font-weight-bold">Đơn giá</label>
                    <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDonGia" runat="server" ControlToValidate="txtDonGia" ErrorMessage="Đơn giá không được rỗng" CssClass="text-danger" Display="Dynamic" />
                    <asp:RangeValidator ID="rvDonGia" runat="server" ControlToValidate="txtDonGia" Type="Integer" MinimumValue="0" MaximumValue="1000000000" ErrorMessage="Đơn giá phải là số >= 0" CssClass="text-danger" Display="Dynamic" />
                </div>
            </div>

            <div class="form-group">
                <label class="font-weight-bold">Hình đại diện</label>
                <asp:FileUpload ID="fuHinh" runat="server" CssClass="form-control-file" />
                <asp:CustomValidator ID="cvHinh" runat="server" ErrorMessage="Hình đại diện không được rỗng" CssClass="text-danger" Display="Dynamic" OnServerValidate="cvHinh_ServerValidate" />
            </div>

            <asp:Button ID="btThem" runat="server" Text="Thêm" CssClass="btn btn-primary" OnClick="btThem_Click" />
        </div>
    </div>
</asp:Content>
