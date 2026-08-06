<%@ Page Title="Manage Appointments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageAppointments.aspx.cs" Inherits="HospitalAppointmentSystem.ManageAppointments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="mb-3">Manage Appointments</h3>

    <asp:GridView ID="gvAppointments" runat="server" CssClass="table table-striped table-bordered"
        AutoGenerateColumns="false" DataKeyNames="AppointmentId" OnRowCommand="gvAppointments_RowCommand"
        EmptyDataText="No appointments found.">
        <Columns>
            <asp:BoundField DataField="PatientName" HeaderText="Patient" />
            <asp:BoundField DataField="DoctorName" HeaderText="Doctor" />
            <asp:BoundField DataField="AppointmentDate" HeaderText="Date &amp; Time" DataFormatString="{0:dd MMM yyyy, hh:mm tt}" />
            <asp:BoundField DataField="Reason" HeaderText="Reason" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:TemplateField HeaderText="Update Status">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CssClass="btn btn-sm btn-success me-1"
                        CommandName="SetStatus" CommandArgument='<%# Eval("AppointmentId") + "|Confirmed" %>'>Confirm</asp:LinkButton>
                    <asp:LinkButton runat="server" CssClass="btn btn-sm btn-secondary me-1"
                        CommandName="SetStatus" CommandArgument='<%# Eval("AppointmentId") + "|Completed" %>'>Complete</asp:LinkButton>
                    <asp:LinkButton runat="server" CssClass="btn btn-sm btn-danger"
                        CommandName="SetStatus" CommandArgument='<%# Eval("AppointmentId") + "|Cancelled" %>'>Cancel</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
