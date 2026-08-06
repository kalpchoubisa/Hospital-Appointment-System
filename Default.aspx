<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HospitalAppointmentSystem._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="p-5 mb-4 bg-light rounded-3 text-center">
        <h1 class="display-6 fw-bold">Welcome to the Hospital Appointment System</h1>
        <p class="col-md-8 mx-auto fs-5">
            Book appointments with our doctors, track their status, and manage your visits online.
        </p>
        <asp:Panel ID="pnlGuest" runat="server">
            <a href="Register.aspx" class="btn btn-primary btn-lg me-2">Register</a>
            <a href="Login.aspx" class="btn btn-outline-primary btn-lg">Login</a>
        </asp:Panel>
    </div>
</asp:Content>
