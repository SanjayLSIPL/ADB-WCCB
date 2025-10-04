<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="TimeLinesNOC.aspx.cs" Inherits="AO_TimeLinesNOC" Title="" %>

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
        <legend style="margin: 0;">Report On Timelines In Issuing NOC</legend>
        <table width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td style="border-style: solid solid solid solid; font-weight: bold; font-family: Tahoma;
                    font-size: Small; color: Black; border-width: 1px; border-color: #C0C0C0; width: 50%;"
                    align="right">
                    <asp:ScriptManager runat="server" ID="scrmgr">
                    </asp:ScriptManager>
                    Report Generation From Date : &nbsp;
                </td>
                <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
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
                <td align="right" colspan="2">
                    <asp:Button ID="btn_Excel" Visible="false" runat="server" Width="100px" CssClass="button"
                        Text="Export to Excel" OnClick="btn_Excel_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <div id="Export" runat="server">
                        <table width="100%">
                            <tr>
                                <td style="width: 50%; vertical-align: top;">
                                    <center>
                                        <asp:Label runat="server" ID="lbl_SampleCol" Font-Bold="True" Font-Names="tahoma"
                                            Font-Size="Smaller" ForeColor="Black"></asp:Label></center>
                                    <asp:GridView runat="server" Width="99%" ShowFooter="false" AutoGenerateColumns="False"
                                        CssClass="mGrid1" ID="grd_SampleColData">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
                                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Sampling Details" DataField="A">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Count" DataField="NOSMPL">
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                                <td style="width: 50%; vertical-align: top;">
                                    <center>
                                        <asp:Label runat="server" ID="lbl_Timelines" Font-Bold="True" Font-Names="tahoma"
                                            Font-Size="Smaller" ForeColor="Black"></asp:Label></center>
                                    <asp:GridView runat="server" Width="99%" ShowFooter="false" AutoGenerateColumns="False"
                                        CssClass="mGrid1" ID="grd_TimelineRep">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                                </EditItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Product Type" DataField="CAT" />
                                            <asp:BoundField HeaderText="Number Of Consignments" DataField="Cons">
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Average Time Taken By Labs" DataField="AVGLAB">
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Total Time Taken For Clearance" DataField="AVGNC">
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
