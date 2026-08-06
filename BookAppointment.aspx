<%@ Page Title="Book Appointment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookAppointment.aspx.cs" Inherits="HospitalAppointmentSystem.BookAppointment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-6">
            <div class="card shadow-sm">
                <div class="card-body">
                    <h4 class="card-title mb-3">Book an Appointment</h4>

                    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-2" />

                    <div class="mb-3">
                        <label class="form-label">Doctor</label>
                        <asp:DropDownList ID="ddlDoctor" runat="server" CssClass="form-select"
                            DataTextField="DisplayText" DataValueField="DoctorId" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Appointment Date &amp; Time</label>
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="DateTimeLocal" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDate"
                            CssClass="text-danger" ErrorMessage="Please choose a date and time" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Reason for Visit</label>
                        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                    </div>

                    <asp:Button ID="btnBook" runat="server" Text="Book Appointment" CssClass="btn btn-primary w-100" OnClick="btnBook_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>
