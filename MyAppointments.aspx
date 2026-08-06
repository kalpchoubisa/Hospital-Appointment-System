<%@ Page Title="My Appointments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyAppointments.aspx.cs" Inherits="HospitalAppointmentSystem.MyAppointments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="mb-3">My Appointments</h3>

    <asp:GridView ID="gvMyAppointments" runat="server" CssClass="table table-striped table-bordered"
        AutoGenerateColumns="false" EmptyDataText="You have no appointments yet.">
        <Columns>
            <asp:BoundField DataField="DoctorName" HeaderText="Doctor" />
            <asp:BoundField DataField="Specialization" HeaderText="Specialization" />
            <asp:BoundField DataField="AppointmentDate" HeaderText="Date &amp; Time" DataFormatString="{0:dd MMM yyyy, hh:mm tt}" />
            <asp:BoundField DataField="Reason" HeaderText="Reason" />
            <asp:TemplateField HeaderText="Status">
                <ItemTemplate>
                    <span class='badge <%# GetStatusBadgeClass(Eval("Status").ToString()) %>'>
                        <%# Eval("Status") %>
                    </span>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
