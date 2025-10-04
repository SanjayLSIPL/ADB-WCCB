<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="FIPS_CategoryMaster.aspx.cs" Inherits="Admin_FIPS_CategoryMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <script src="../JS/FIPS_AdminCommonJS.js"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link rel="stylesheet" type="text/css" href="../CSS/ToggleActiveInactive.css" />
    <script src="../JS/ToggleActiveInactive.js"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePnlSelect" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table style="width: 100%" class="table table-bordered table-striped">
                <tr style="padding: 0px;">
                    <td class="pageHeading2" colspan="6">
                        <div class="box-body text-center" style="height: 30px;">
                            <h4 class="text" style="font-weight: 900; width: 100%; float: left; padding-left: 0%;">Manage Category Detail</h4>
                            <asp:Label ID="lblMode" Visible="false" runat="server" Text="Load"></asp:Label>
                            <asp:Label ID="lblCategoryID" Visible="false" runat="server"></asp:Label>
                        </div>
                        <div style="width: 40%; float: right; text-align: right">
                            <div style="float: right;">
                                <input type="checkbox" id="LegendChkInactive" disabled="disabled" class="MyToggleCheckbox cmn-toggle cmn-toggle-round">
                                <label class="MyToggleLabel" for="LegendChkInactive"></label>
                            </div>
                            <div style="float: right; font-size: 18px; font-weight: bold; margin-right: 5px;">Inactive</div>
                            <div style="float: right; margin-right: 12px;">
                                <input type="checkbox" id="LegendChkActive" disabled="disabled" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" checked="checked">
                                <label class="MyToggleLabel" for="LegendChkActive"></label>
                            </div>
                            <div style="float: right; font-size: 18px; font-weight: bold; margin-right: 5px;">Active</div>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="1" runat="server" AssociatedUpdatePanelID="UpdatePnlSelect">
                            <ProgressTemplate>
                                <div class="divWaiting">
                                    <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="../Icons/Wait.gif" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </td>
                </tr>
                <tr>
                    <td class="pageHeading" colspan="6">
                        <asp:Label ID="lblHead" Font-Bold="true" runat="server" Text="Search Category"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 10%;"><b>Category</b></td>
                    <td style="width: 20%;">
                        <asp:TextBox ID="txtCategory" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCategory" FilterMode="ValidChars" FilterType="Custom"
                            ValidChars="-/0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ ">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                    <td style="width: 14%;"><b>Active Status</b></td>
                    <td style="width: 20%;">
                        <asp:DropDownList ID="ddlStatus" CssClass="form-control" AutoPostBack="false" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td style="width: 22%;">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-success" OnClick="btnSearch_Click" />&nbsp;
                        <asp:Button ID="btncancel" runat="server" Text="Reset" CssClass="btn btn-success" OnClick="btncancel_Click" />
                    </td>
                    <td style="width: 12%; text-align: right;">
                        <asp:Button ID="linkAddNewCategory" runat="server" CausesValidation="false" Text="Add Category" OnClick="linkAddNewCategory_Click" CssClass="btn btn-success"></asp:Button>
                    </td>
                </tr>
                <tr>
                    <td colspan="6" style="text-align: center"></td>
                </tr>
                <tr runat="server" id="tr_Grd_Result">
                    <td style="text-align: center" colspan="6">
                        <asp:GridView Width="100%" ID="Grd_Result" runat="server" AutoGenerateColumns="False" AllowPaging="false" PageSize="500"
                            EmptyDataRowStyle-Font-Bold="true" EmptyDataText="No Category found for current selection!" EmptyDataRowStyle-ForeColor="Red" EmptyDataRowStyle-HorizontalAlign="Center" CssClass="table table-bordered">
                            <HeaderStyle CssClass="GridsubHeader" HorizontalAlign="Center" />
                            <RowStyle HorizontalAlign="Left" />
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="3%" HeaderStyle-Width="3%">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex +1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Category" DataField="Category" ItemStyle-Width="15%" HeaderStyle-Width="15%" />
                                <%--<asp:BoundField HeaderText="Active Status" DataField="IsActive" ItemStyle-Width="10%" HeaderStyle-Width="10%" />--%>
                                <asp:TemplateField HeaderText="Active Status" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                    <ItemTemplate>
                                        <div class="switch">
                                            <input id="ChkActive" checked='<%# Convert.ToBoolean(Eval("IsActive").ToString()=="True" ? true : false) %>' runat="server" class="MyToggleCheckbox cmn-toggle cmn-toggle-round" type="checkbox">
                                            <label class="MyToggleLabel" for="ChkActive"></label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Last Update Details" ItemStyle-Width="22%" HeaderStyle-Width="22%">
                                    <ItemTemplate>
                                        <%-- <div><strong>Updated By : </strong><%# Eval("UpdatedBy") %></div>
                                        <div><strong>Updated On : </strong><%# String.Format("{0:dd/MMM/yyyy hh:mm tt}", Eval("UpdatedOn")) %></div>--%>
                                        <div>By : <%# Eval("UpdatedBy") %></div>
                                        <div>On : <%# String.Format("{0:dd/MMM/yyyy hh:mm tt}", Eval("UpdatedOn")) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%" HeaderStyle-Width="10%">
                                    <ItemTemplate>
                                        <div>
                                            <asp:LinkButton ID="LinkEditCat" runat="server" data-CategoryName='<%#Eval("Category") %>' CommandArgument='<%#Eval("CategoryID") %>'
                                                CommandName='<%#Eval("IsActive") %>' Text="Edit" OnClick="LinkEditCat_Click"></asp:LinkButton>
                                        </div>
                                        <div>
                                            <%--<asp:LinkButton ID="LinkToggleStatus"  OnClientClick="return confirm('Are you sure to change the active status?');" runat="server" CommandArgument='<%#Eval("CategoryID") %>' CommandName='<%#Eval("IsActive") %>'
                                                Text='<%# Eval("IsActive").ToString()=="True"?"Make Inactive":"Make Active" %>' OnClick="LinkToggleStatus_Click"></asp:LinkButton>--%>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" />
            <asp:AsyncPostBackTrigger ControlID="btncancel" />
            <asp:AsyncPostBackTrigger ControlID="Grd_Result" />
            <asp:AsyncPostBackTrigger ControlID="linkAddNewCategory" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

