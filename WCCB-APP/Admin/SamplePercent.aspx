<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SamplePercent.aspx.cs" Inherits="Admin_SamplePercent" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style>
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Report On Sampling Percentage Against BOEs</legend>
        <table cellpadding="0" cellspacing="0" width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td align="center" colspan="4" style="font-family: Tahoma; height: 25px; font-size: smaller;
                    font-weight: bold; color: #000000; border-style: solid solid none solid; border-width: 1px;
                    border-color: #808080">
                    Enter From Date & To Date and Click On "Generate Report" To Generate A Report For
                    Specific Period Or Click On "Report From Begining" To Generate A Report From 01/01/2011
                    Till Today.
                </td>
            </tr>
            <tr>
                <td align="right" style="border: 1px solid #808080; height: 25px; width: 25%; font-family: Tahoma;
                    font-size: smaller; font-weight: bold; color: #000000;">
                    <asp:ScriptManager runat="server" ID="scrmgr">
                    </asp:ScriptManager>
                    From Date :
                </td>
                <td align="left" style="border-style: solid solid solid none; height: 25px; width: 25%;
                    border-width: 1px; border-color: #808080">
                    &nbsp;
                    <asp:TextBox onkeypress="return false;" ToolTip="Select From Date & To Date To Generate A Report"
                        onkeydown="return false;" onpaste="return false;" runat="server" ID="txt_StartDT"></asp:TextBox>
                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txt_StartDT"
                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                    </cc1:TextBoxWatermarkExtender>
                    <cc1:CalendarExtender ID="CE_txtIssueDate" TargetControlID="txt_StartDT" Format="dd/MM/yyyy"
                        runat="server">
                    </cc1:CalendarExtender>
                </td>
                <td align="right" style="border-style: solid solid solid none; height: 25px; font-family: Tahoma;
                    font-size: smaller; font-weight: bold; color: #000000; width: 25%; border-width: 1px;
                    border-color: #808080">
                    To Date :
                </td>
                <td align="left" style="border-style: solid solid solid none; height: 25px; width: 25%;
                    border-width: 1px; border-color: #808080">
                    &nbsp;
                    <asp:TextBox onkeypress="return false;" onkeydown="return false;" ToolTip="Select From Date & To Date To Generate A Report"
                        onpaste="return false;" runat="server" ID="txt_ToDT"></asp:TextBox>
                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_ToDT"
                        WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                    </cc1:TextBoxWatermarkExtender>
                    <cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txt_ToDT" Format="dd/MM/yyyy"
                        runat="server">
                    </cc1:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:Button runat="server" Width="150px" ID="btn_Submit" Text="Generate Report" CssClass="button"
                        OnClick="btn_Submit_Click" />
                    &nbsp;&nbsp;
                    <asp:Button runat="server" Width="150px" ID="btn_Cancel" Text="Report From Begining"
                        CssClass="button" OnClick="btn_Cancel_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView runat="server" ShowFooter="true" FooterStyle-Font-Bold="true" ID="grd_SmplSummary"
                        Width="100%" AutoGenerateColumns="False" CssClass="mGrid1" OnRowDataBound="grd_SmplSummary_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="Port" HeaderText="Port">
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="BOE" HeaderText="Number Of BOEs">
                                <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CONS" HeaderText="Number Of Consignment(s)">
                                <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SAMP" HeaderText="Number Of Samples">
                                <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PERC" HeaderText="Percentage Of Sampling">
                                <HeaderStyle Width="15%" HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                    <br />
                    <center>
                        <asp:Label runat="server" ID="lbl_Report" Font-Bold="True" Font-Names="Tahoma" 
                            Font-Size="Smaller" ForeColor="Black"></asp:Label></center>
                </td>
            </tr>
        </table>
        <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
            background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
            font-weight: bold; color: #CC0066;">
            <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
        </div>
    </fieldset>
</asp:Content>
