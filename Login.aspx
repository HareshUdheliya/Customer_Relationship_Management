<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CRM_PROJECT.Login" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <title>Login | CRM System</title>
    <link rel="stylesheet" href="css/pages/login.css" />
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div class="crm-auth-wrapper">
        <div class="card crm-auth-card login-auth-card">
            <div class="card-body p-4 p-sm-5">
                <div class="card-header-brand text-center mb-4">
                    <div class="login-brand-icon mx-auto"><i class="bx bx-bxs-dashboard"></i></div>
                    <h4 class="fw-bold mb-1">CRM <span class="text-primary">System</span></h4>
                    <p class="text-muted small mb-0">Sign in to access your dashboard</p>
                </div>

                <div class="alert alert-danger d-none" id="loginError" role="alert"></div>
                <asp:Literal ID="litMsg" runat="server" />

                <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnLogin">
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email Address</asp:Label>
                        <asp:TextBox runat="server" TextMode="Email" CssClass="form-control" ID="txtEmail" placeholder="Enter Email" />
                    </div>
                    <div class="mb-3">
                        <div class="d-flex justify-content-between">
                            <asp:Label runat="server" AssociatedControlID="txtPassword" CssClass="form-label">Password</asp:Label>
                            <asp:LinkButton runat="server" CssClass="small text-primary" CausesValidation="false" OnClientClick="alert('Please contact your administrator to reset your password.'); return false;">Forgot password?</asp:LinkButton>
                        </div>
                        <asp:TextBox runat="server" TextMode="Password" CssClass="form-control" ID="txtPassword" placeholder="Enter Password" />
                    </div>
                    <asp:Button runat="server" ID="btnLogin" CssClass="btn btn-primary w-100 py-2 fw-semibold" Text="Sign In" OnClick="btnLogin_Click" />
                </asp:Panel>

                <div class="text-center mt-4 pt-3 border-top">
                    <p class="mb-2 text-muted small">
                        Don't have an account?
            <asp:HyperLink runat="server" NavigateUrl="~/Register.aspx" CssClass="fw-bold login-register-link">Register Now</asp:HyperLink>
                    </p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ScriptContent" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <script src="js/pages/login.js"></script>
</asp:Content>
