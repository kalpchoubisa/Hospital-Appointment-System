<%@ Page Title="Doctors" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Doctors.aspx.cs" Inherits="HospitalAppointmentSystem.Doctors" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="mb-3">Our Doctors</h3>

    <asp:Panel ID="pnlAddDoctor" runat="server" CssClass="card mb-4">
        <div class="card-body">
            <h5 class="card-title">Add a Doctor</h5>
            <div class="row g-2">
                <div class="col-md-3">
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Full Name" />
                </div>
                <div class="col-md-3">
                    <asp:TextBox ID="txtSpecialization" runat="server" CssClass="form-control" placeholder="Specialization" />
                </div>
                <div class="col-md-3">
                    <asp:TextBox ID="txtAvailableDays" runat="server" CssClass="form-control" placeholder="Available Days" />
                </div>
                <div class="col-md-2">
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Phone" />
                </div>
                <div class="col-md-1">
                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary w-100" OnClick="btnAdd_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:GridView ID="gvDoctors" runat="server" CssClass="table table-striped table-bordered"
        AutoGenerateColumns="false" DataKeyNames="DoctorId" OnRowCommand="gvDoctors_RowCommand">
        <Columns>
            <asp:BoundField DataField="FullName" HeaderText="Name" />
            <asp:BoundField DataField="Specialization" HeaderText="Specialization" />
            <asp:BoundField DataField="AvailableDays" HeaderText="Available Days" />
            <asp:BoundField DataField="Phone" HeaderText="Phone" />
            <asp:TemplateField HeaderText="">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-sm btn-outline-danger"
                        CommandName="DeleteDoctor" CommandArgument='<%# Eval("DoctorId") %>'
                        OnClientClick="return confirm('Remove this doctor?');" Visible='<%# IsAdmin %>'>Remove</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
