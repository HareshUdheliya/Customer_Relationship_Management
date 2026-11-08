<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Pipeline.aspx.cs" Inherits="CRM_PROJECT.Pipeline" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <title>Lead Pipeline | CRM System</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div class="crm-page-head">
        <div class="d-flex align-items-center gap-3">
            <div class="crm-page-icon"><i class="bx bx-columns"></i></div>
            <div>
                <h4 class="mb-0">Lead Pipeline</h4>
                <span class="text-muted">Move leads from first contact to deal won using the arrows.</span>
            </div>
        </div>
        <div class="d-flex gap-2 align-items-center flex-wrap">
            <div class="crm-total-pill">
                <span class="text-muted">Open pipeline value</span>
                <strong>Rs.
                    <asp:Literal ID="litTotalValue" runat="server" Text="0" /></strong>
            </div>
            <asp:HyperLink runat="server" NavigateUrl="~/Leads.aspx" CssClass="btn btn-primary"><i class="bx bx-plus me-1"></i>Add Lead</asp:HyperLink>
        </div>
    </div>

    <asp:Literal ID="litMsg" runat="server" />

    <div class="kb-board">
        <asp:Repeater ID="rptBoard" runat="server" EnableViewState="false" OnItemDataBound="rptBoard_ItemDataBound">
            <ItemTemplate>
                <div class="kb-col">
                    <div class="kb-head" style='border-top-color:<%# Eval("Color") %>'>
                        <div><i class='bx <%# Eval("Icon") %>' style='color:<%# Eval("Color") %>'></i> <strong><%# Eval("Stage") %></strong></div>
                        <span class="kb-count"><%# Eval("Count") %></span>
                    </div>
                    <div class="kb-sum">Rs. <%# Eval("SumText") %></div>

                    <asp:Repeater ID="rptCards" runat="server" EnableViewState="false">
                        <ItemTemplate>
                            <div class="kb-card" style='border-left-color:<%# Eval("Color") %>'>
                                <div class="kb-name"><%#: Eval("LeadName") %></div>
                                <asp:PlaceHolder ID="phCompany" runat="server">
                                    <div class="kb-line"><i class="bx bx-building-house"></i> <%#: Eval("Company") %></div>
                                </asp:PlaceHolder>
                                <div class="kb-line"><i class="bx bx-rupee"></i> <%# Eval("ValueText") %></div>
                                <div class="kb-line"><i class="bx bx-user"></i> <%#: Eval("OwnerText") %></div>
                                <asp:PlaceHolder ID="phSource" runat="server">
                                    <span class="badge st-New"><%#: Eval("Source") %></span>
                                </asp:PlaceHolder>
                                <div class="kb-actions">
                                    <asp:HyperLink ID="hlPrev" runat="server" CssClass="crm-act crm-act-edit"><i class="bx bx-chevron-left"></i></asp:HyperLink>
                                    <asp:HyperLink ID="hlNext" runat="server" CssClass="crm-act crm-act-edit"><i class="bx bx-chevron-right"></i></asp:HyperLink>
                                    <asp:HyperLink ID="hlWon" runat="server" CssClass="crm-act crm-act-ok" ToolTip="Mark as Won"><i class="bx bx-trophy"></i></asp:HyperLink>
                                    <asp:HyperLink ID="hlLost" runat="server" CssClass="crm-act crm-act-del" ToolTip="Mark as Lost"><i class="bx bx-x"></i></asp:HyperLink>
                                    <asp:HyperLink ID="hlConvert" runat="server" CssClass="crm-act crm-act-ok" ToolTip="Convert to Customer"><i class="bx bx-user-check"></i></asp:HyperLink>
                                    <asp:HyperLink ID="hlReopen" runat="server" CssClass="crm-act crm-act-edit" ToolTip="Re-open as New"><i class="bx bx-refresh"></i></asp:HyperLink>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                        <div class="kb-empty">No leads</div>
                    </asp:PlaceHolder>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</asp:Content>

<asp:Content ID="ScriptContent" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
</asp:Content>
