<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PrdCatRep.aspx.cs" Inherits="Admin_PrdCatRep" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Product Category Wise Report</legend>
        <table width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td style="border: 1px solid #C0C0C0; color: Black; font-weight: bold; font-family: Tahoma;
                    font-size: Small; width: 50%;" align="right">
                    <asp:ScriptManager runat="server" ID="scrmgr">
                    </asp:ScriptManager>
                    Select Port : &nbsp;
                </td>
                <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                    width: 50%;" align="left">
                    &nbsp;<asp:DropDownList runat="server" ID="drp_Port">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="border-style: none solid solid solid; font-weight: bold; font-family: Tahoma;
                    font-size: Small; color: Black; border-width: 1px; border-color: #C0C0C0; width: 50%;"
                    align="right">
                    Report Generation From Date : &nbsp;
                </td>
                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                    width: 50%;" align="left">
                    &nbsp;<asp:TextBox runat="server" onkeypress="return false;" onkeydown="return false;"
                        ID="txt_FromDt"></asp:TextBox><cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2"
                            runat="server" TargetControlID="txt_FromDt" WatermarkCssClass="TextWatermarkCss"
                            WatermarkText="for example: dd/MM/YYYY">
                        </cc1:TextBoxWatermarkExtender>
                    <cc1:CalendarExtender ID="CE_txtIssueDate" TargetControlID="txt_FromDt" Format="dd/MM/yyyy"
                        runat="server">
                    </cc1:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td style="width: 50%; border-style: none solid solid solid; font-weight: bold; font-family: Tahoma;
                    font-size: Small; color: Black; border-width: 1px; border-color: #C0C0C0;" align="right">
                    Report Generation To Date : &nbsp;
                </td>
                <td style="width: 50%; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;"
                    align="left">
                    &nbsp;<asp:TextBox runat="server" onkeypress="return false;" onkeydown="return false;"
                        ID="txt_ToDT"></asp:TextBox><cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3"
                            runat="server" TargetControlID="txt_ToDT" WatermarkCssClass="TextWatermarkCss"
                            WatermarkText="for example: dd/MM/YYYY">
                        </cc1:TextBoxWatermarkExtender>
                    <cc1:CalendarExtender ID="CE_txtIssueDate2" TargetControlID="txt_ToDT" Format="dd/MM/yyyy"
                        runat="server">
                    </cc1:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center" style="border-style: none solid solid solid; border-width: 1px;
                    border-color: #C0C0C0">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: Small;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                    <asp:Button runat="server" ID="btn_Generate" CssClass="button" Text="Generate Report"
                        Width="150px" OnClick="btn_Generate_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <center>
                        <asp:Label runat="server" ID="lbl_Results" Font-Bold="True" Font-Names="Tahoma" 
                            Font-Size="Smaller" ForeColor="Black"></asp:Label></center>
                    <asp:GridView runat="server" Width="99%" ShowFooter="true" AutoGenerateColumns="False"
                        CssClass="mGrid1" ID="grd_ProductWiseRep" OnRowDataBound="grd_ProductWiseRep_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="Product" HeaderText="Product Category">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Cons" HeaderText="Number Of Consignment(s)">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Qty" HeaderText="Quantity (In MTs)">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Val" HeaderText="Value (In Crores)">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Sam" HeaderText="Number Of Sample(s)">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="NOC" HeaderText="Number Of NOCs">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
