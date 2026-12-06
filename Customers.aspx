<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Customers.aspx.cs" Inherits="CRM_PROJECT.Customers" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <title>Customers | CRM System</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="crm-page-head">
        <div class="d-flex align-items-center gap-3">
            <div class="crm-page-icon"><i class="bx bx-user"></i></div>
            <div>
                <h4 class="mb-0">Customers</h4>
                <span class="text-muted">Manage customer records and account activity.</span>
            </div>
        </div>
        <div class="crm-total-pill">
            <span class="text-muted">Total records</span>
            <strong>
                <asp:Literal ID="litTotal" runat="server" Text="0" /></strong>
        </div>
    </div>

    <asp:Literal ID="litMsg" runat="server" />

    <div class="card crm-panel mb-4">
        <div class="card-header crm-panel-head">
            <h5 class="mb-0"><i class="bx bx-edit me-2"></i>
                <asp:Label ID="lblFormTitle" runat="server" Text="Add New Customer" /></h5>
        </div>
        <div class="card-body">
            <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnSave">
                <div class="row g-3">
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="txtFullName" CssClass="form-label">Full Name <span class="text-danger">*</span></asp:Label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="e.g. Ritika Shah" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="txtCompany" CssClass="form-label">Company</asp:Label>
                        <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" placeholder="e.g. Nova Traders" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email</asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="name@company.com" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="txtPhone" CssClass="form-label">Phone</asp:Label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+91 98765 43210" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="txtCity" CssClass="form-label">City</asp:Label>
                        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="e.g. Ahmedabad" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlStatus" CssClass="form-label">Status</asp:Label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Active">Active</asp:ListItem>
                            <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                            <asp:ListItem Value="Prospect">Prospect</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlAssignedTo" CssClass="form-label">Assigned To</asp:Label>
                        <asp:DropDownList ID="ddlAssignedTo" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="mt-4 d-flex gap-2 flex-wrap">
                    <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary px-4" OnClick="btnSave_Click"><i class="bx bx-save me-1"></i>Save Customer</asp:LinkButton>
                    <asp:LinkButton ID="btnCancel" runat="server" CssClass="btn btn-label-secondary px-4" OnClick="btnCancel_Click" CausesValidation="false"><i class="bx bx-x me-1"></i>Cancel</asp:LinkButton>
                </div>
            </asp:Panel>
        </div>
    </div>

    <div class="card crm-panel">
        <div class="card-header crm-panel-head d-flex flex-wrap justify-content-between align-items-center gap-2">
            <h5 class="mb-0"><i class="bx bx-list-ul me-2"></i>All Customers</h5>

            <div class="d-flex gap-2 flex-wrap">
                <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="crm-search-box">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search..." />
                    <asp:LinkButton ID="btnSearch" runat="server" CssClass="btn btn-primary" OnClick="btnSearch_Click"><i class="bx bx-search"></i></asp:LinkButton>
                    <asp:LinkButton ID="btnReset" runat="server" CssClass="btn btn-label-secondary" OnClick="btnReset_Click"><i class="bx bx-refresh"></i></asp:LinkButton>
                </asp:Panel>


                <asp:Button ID="btnGenerateReport"
                    runat="server"
                    Text="Generate Report"
                    CssClass="btn btn-success px-3"
                    OnClick="btnGenerateReport_Click"
                    CausesValidation="false"
                    UseSubmitBehavior="true" />

            </div>
        </div>

        <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" />
        <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                CssClass="table crm-table align-middle mb-0" GridLines="None" BorderWidth="0"
                EmptyDataText="No records found. Add your first record using the form above."
                OnRowCommand="gv_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="#" />
                    <asp:BoundField DataField="FullName" HeaderText="Name" />
                    <asp:BoundField DataField="Company" HeaderText="Company" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                    <asp:BoundField DataField="City" HeaderText="City" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class='badge st-<%# Eval("Status").ToString().Replace(" ", "") %>'><%# Eval("Status") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AssignedName" HeaderText="Owner" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" NavigateUrl='<%# "~/CustomerDetails.aspx?id=" + Eval("Id") %>' CssClass="crm-act crm-act-view" ToolTip="View Customer 360"><i class="bx bx-show"></i></asp:HyperLink>
                            <asp:LinkButton runat="server" CommandName="cmd_edt" CommandArgument='<%# Eval("Id") %>' CssClass="crm-act crm-act-edit" ToolTip="Edit"><i class="bx bx-edit-alt"></i></asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="cmd_dlt" CommandArgument='<%# Eval("Id") %>' CssClass="crm-act crm-act-del" ToolTip="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');"><i class="bx bx-trash"></i></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

</asp:Content>

<asp:Content ID="ScriptContent" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
</asp:Content>
