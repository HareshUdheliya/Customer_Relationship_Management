<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Notes.aspx.cs" Inherits="CRM_PROJECT.Notes" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <title>Customer Notes | CRM System</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="crm-page-head">
        <div class="d-flex align-items-center gap-3">
            <div class="crm-page-icon"><i class="bx bx-note"></i></div>
            <div>
                <h4 class="mb-0">Customer Notes</h4>
                <span class="text-muted">Keep important details and conversations for every customer.</span>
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
                <asp:Label ID="lblFormTitle" runat="server" Text="Add New Note" /></h5>
        </div>
        <div class="card-body">
            <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnSave">
                <div class="row g-3">
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="ddlCustomerId" CssClass="form-label">Customer <span class="text-danger">*</span></asp:Label>
                        <asp:DropDownList ID="ddlCustomerId" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <asp:Label runat="server" AssociatedControlID="txtTitle" CssClass="form-label">Note Title <span class="text-danger">*</span></asp:Label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="e.g. Price discussion" />
                    </div>
                    <div class="col-12">
                        <asp:Label runat="server" AssociatedControlID="txtNoteText" CssClass="form-label">Note <span class="text-danger">*</span></asp:Label>
                        <asp:TextBox ID="txtNoteText" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Write your note here..." />
                    </div>
                </div>
                <div class="mt-4 d-flex gap-2 flex-wrap">
                    <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary px-4" OnClick="btnSave_Click"><i class="bx bx-save me-1"></i>Save Note</asp:LinkButton>
                    <asp:LinkButton ID="btnCancel" runat="server" CssClass="btn btn-label-secondary px-4" OnClick="btnCancel_Click" CausesValidation="false"><i class="bx bx-x me-1"></i>Cancel</asp:LinkButton>
                </div>
            </asp:Panel>
        </div>
    </div>

    <div class="card crm-panel">
        <div class="card-header crm-panel-head d-flex flex-wrap justify-content-between align-items-center gap-2">
            <h5 class="mb-0"><i class="bx bx-list-ul me-2"></i>All Customer Notes</h5>

            <div class="d-flex gap-2 flex-wrap">
                <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="crm-search-box">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search..." />
                    <asp:LinkButton ID="btnSearch" runat="server" CssClass="btn btn-primary" OnClick="btnSearch_Click"><i class="bx bx-search"></i></asp:LinkButton>
                    <asp:LinkButton ID="btnReset" runat="server" CssClass="btn btn-label-secondary" OnClick="btnReset_Click"><i class="bx bx-refresh"></i></asp:LinkButton>
                </asp:Panel>

                <asp:Button
                    ID="btnGenerateReport"
                    runat="server"
                    Text="Generate Report"
                    CssClass="btn btn-success px-3"
                    OnClick="btnGenerateReport_Click"
                    CausesValidation="false"
                    UseSubmitBehavior="true" />

            </div>
            <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" />

        </div>
        <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                CssClass="table crm-table align-middle mb-0" GridLines="None" BorderWidth="0"
                EmptyDataText="No records found. Add your first record using the form above."
                OnRowCommand="gv_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="#" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="NoteText" HeaderText="Note" ItemStyle-CssClass="crm-cell-long" />
                    <asp:BoundField DataField="CreatedBy" HeaderText="Added By" />
                    <asp:BoundField DataField="CreatedDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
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
