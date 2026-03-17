<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="QTTour.aspx.cs" Inherits="Exam_HoTen.QTTour" %>

<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
    <h2>TRANG QUẢN TRỊ TOUR</h2>
    <hr />

    <div class="row mb-3 align-items-center">
        <div class="col-md-7">
            <div class="form-inline">
                <label class="mr-2 font-weight-bold">Tên tour</label>
                <asp:TextBox ID="txtTenTour" runat="server" CssClass="form-control mr-2" Width="200" placeholder="Đà nẵng"></asp:TextBox>
                <asp:DropDownList ID="ddlDiaDiem" runat="server" CssClass="form-control mr-2"></asp:DropDownList>
                <asp:Button ID="btTraCuu" runat="server" Text="Tra cứu" CssClass="btn btn-info" OnClick="btTraCuu_Click" />
            </div>
        </div>
        <div class="col-md-5 text-right">
            <a href="ThemTour.aspx" class="btn btn-primary">Thêm Tour Mới</a>
        </div>
    </div>

    <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger font-weight-bold" EnableViewState="false"></asp:Label>

    <asp:GridView ID="gvTour" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-hover w-100"
        HeaderStyle-CssClass="bg-secondary text-white" DataKeyNames="MaTour" AllowPaging="true" PageSize="5"
        OnPageIndexChanging="gvTour_PageIndexChanging" OnRowEditing="gvTour_RowEditing" OnRowCancelingEdit="gvTour_RowCancelingEdit"
        OnRowUpdating="gvTour_RowUpdating" OnRowDeleting="gvTour_RowDeleting">
        <PagerSettings Mode="Numeric" Position="Bottom" />
        <Columns>
            <asp:TemplateField HeaderText="Tên tour">
                <ItemTemplate>
                    <span class="text-primary font-weight-bold"><%# Eval("TenTour") %></span>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="">
                <HeaderStyle Width="220px" />
                <ItemStyle Width="220px" />
                <ItemTemplate>
                    <img class="img-fluid" style="max-width:200px" src='<%# "Hinh_Tour/" + Eval("Hinh") %>' alt="Hình tour" />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Đơn giá">
                <ItemTemplate>
                    <span class="text-dark font-weight-bold"><%# String.Format("{0:0,0} đồng", Eval("Dongia")) %></span>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtDonGia" runat="server" CssClass="form-control" Text='<%# Bind("Dongia") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Số ngày">
                <HeaderStyle Width="90px" />
                <ItemStyle HorizontalAlign="Center" />
                <ItemTemplate>
                    <%# Eval("SoNgay") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtSoNgay" runat="server" CssClass="form-control" Width="80" Text='<%# Bind("SoNgay") %>' />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="">
                <ItemStyle HorizontalAlign="Center" Width="120px" />
                <ItemTemplate>
                    <asp:LinkButton ID="lbSua" runat="server" CommandName="Edit" CssClass="btn btn-success btn-sm mr-1">Sửa</asp:LinkButton>
                    <asp:LinkButton ID="lbXoa" runat="server" CommandName="Delete" CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Xóa tour này?');">Xóa</asp:LinkButton>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:LinkButton ID="lbCapNhat" runat="server" CommandName="Update" CssClass="btn btn-success btn-sm mr-1">Lưu</asp:LinkButton>
                    <asp:LinkButton ID="lbHuy" runat="server" CommandName="Cancel" CssClass="btn btn-secondary btn-sm">Hủy</asp:LinkButton>
                </EditItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

</asp:Content>
