<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="TestAjax.aspx.cs" Inherits="AO_TestAjax" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="t" runat="server">
    </asp:ScriptManager>
    <div style="width: 100%;">
        <asp:Panel runat="server" ID="panel1">
            <div style="font-weight: bold;">
                <table width="100%">
                    <tr>
                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                            Click Here For Search Options
                            <asp:Label ID="Label1" runat="server" Text="112"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
            <div>
                <table width="100%">
                    <%--<tr valign="top">--%>
                    <tr>
                        <td align="left">
                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                <tr>
                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                        ConsignmentID
                                    </td>
                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                            runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2012110000XXXX">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                        font-size: small;">
                                        Exporting Country
                                    </td>
                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                        padding-left: 5px; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        BOE No.
                                    </td>
                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        padding-left: 5px">
                                        <asp:TextBox ID="txtBOES" runat="server" MaxLength="7" onkeypress="return isNumberKey(event);"
                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                            runat="server" TargetControlID="txtBOES" WatermarkText="6788XXX">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        padding-left: 5px">
                                        IE CODE
                                    </td>
                                    <td style="font-size: small; text-align: left; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtIECODS" runat="server" MaxLength="10" onkeypress="return isNumberKey(event);"
                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                            runat="server" TargetControlID="txtIECODS" WatermarkText="0306001XXX">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                        border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                        padding-left: 5px">
                                        BOE From Date
                                    </td>
                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        padding-left: 5px">
                                        <asp:TextBox ID="txtBOEFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtBOEFrmDate"
                                            PopupButtonID="txtBOEFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                            runat="server" TargetControlID="txtBOEFrmDate" WatermarkText="DD/MM/YYYY">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        padding-left: 5px">
                                        BOE To Date
                                    </td>
                                    <td style="font-size: small; text-align: left; font-weight: bold; color: #000000;
                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        padding-left: 5px">
                                        <asp:TextBox ID="txtBOEToDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtBOEToDate"
                                            PopupButtonID="txtBOEToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                            runat="server" TargetControlID="txtBOEToDate" WatermarkText="DD/MM/YYYY">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                        font-size: small;">
                                        Applied From Date
                                    </td>
                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtSrchFDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <%-- <asp:Image ID="img_CalFrom" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter From Date." />--%>
                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtSrchFDate"
                                            PopupButtonID="txtSrchFDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                            runat="server" TargetControlID="txtSrchFDate" WatermarkText="DD/MM/YYYY">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                        font-size: small;">
                                        Applied To Date
                                    </td>
                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; padding-left: 5px">
                                        <asp:TextBox ID="txtSrchTDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtSrchTDate"
                                            PopupButtonID="txtSrchTDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                            runat="server" TargetControlID="txtSrchTDate" WatermarkText="DD/MM/YYYY">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <%--<tr>
                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                        border-width: 1px; border-color: #C0C0C0">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                            OnClick="btnSearch_Click" OnClientClick="return Velidate();" />
                                        <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                            OnClick="btnViewAll_Click" />
                                    </td>
                                </tr>--%>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
            ExpandedSize="300" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
            AutoCollapse="False" AutoExpand="False" ScrollContents="True" TextLabelID="Label1"
            CollapsedText="Show Details..." ExpandedText="Hide Details" ImageControlID="Image1"
            ExpandDirection="Vertical" ExpandedImage="~/Images/Epend1.png" CollapsedImage="~/Images/Epend2.png">
        </cc1:CollapsiblePanelExtender>
        
        <%--<cc1:CollapsiblePanelExtender runat="server" ID="cpe" TargetControlID="panel2" CollapseControlID="panel1"
            ExpandControlID="panel1" Collapsed="true" CollapsedSize="0" ExpandedSize="150"
            ExpandedText="(Show Details...)" CollapsedText="(Hide Details...)" TextLabelID="textLabel">
        </cc1:CollapsiblePanelExtender>--%>
    </div>
</asp:Content>
