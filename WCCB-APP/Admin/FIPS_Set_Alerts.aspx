<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="FIPS_Set_Alerts.aspx.cs" Inherits="Admin_FIPS_Set_Alerts" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">FIPS Alerts</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="font-family: Tahoma; font-size: larger;
                        font-weight: bold; margin-top: 15px;">
                        <tr>
                            <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                font-family: Tahoma; font-size: small; font-weight: bold;">
                                8 Digits HS Code
                            </td>
                            <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px">
                                <asp:TextBox ID="txtHSCode" CssClass="textEntry" Width="170px" runat="server"></asp:TextBox>
                            </td>
                            <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                font-family: Tahoma; font-size: small; font-weight: bold;">
                                IE Code
                            </td>
                            <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; padding-left: 5px">
                                <asp:TextBox ID="txtIECode" CssClass="textEntry" Width="170px" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                padding-left: 5px; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                Country
                            </td>
                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:DropDownList ID="ddlCntry" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                Alert Type
                            </td>
                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:RadioButtonList ID="rdlAlertType" RepeatDirection="Horizontal" runat="server" Width="65%">
                                    <asp:ListItem Selected="True" Text="Mandatory Test" Value="M"></asp:ListItem>
                                    <asp:ListItem Text="Banned" Value="B"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                Alert From Date
                            </td>
                            <td style="font-size: small; text-align: left; font-weight: bold; color: #000000;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtADFrmDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                    onPaste="return false"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtADFrmDate"
                                    PopupButtonID="txtADFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                    runat="server" TargetControlID="txtADFrmDate" WatermarkText="DD/MM/YYYY">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                Alert To Date
                            </td>
                            <td style="font-size: small; text-align: left; font-weight: bold; color: #000000;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:TextBox ID="txtADToDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                    onPaste="return false"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtADToDate"
                                    PopupButtonID="txtADToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                    runat="server" TargetControlID="txtADToDate" WatermarkText="DD/MM/YYYY">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button ID="btn_SetAlert" runat="server" Text="Set Alert" CssClass="button" Width="70px"
                                    OnClick="btn_SetAlert_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <div style="width: 100%;">
                                    <asp:Panel runat="server" ID="panel1">
                                        <div style="font-weight: bold;">
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                                        Click Here For Search Options
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>
                                                    <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                                        <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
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
                                                                    8 Digits HS Code
                                                                </td>
                                                                <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                                    border-color: #C0C0C0; padding-left: 5px">
                                                                    <asp:TextBox ID="txtSrchHSCodeID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                                </td>
                                                                <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                                    text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                                    font-size: small;">
                                                                    IE Code
                                                                </td>
                                                                <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                                    border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                    <asp:TextBox ID="txtSrchIECODS" runat="server" Font-Names="Tahoma" MaxLength="10"
                                                                        onkeypress="return isNumberKey(event);" Width="170px"></asp:TextBox>
                                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtSrchIECODS"
                                                                        WatermarkCssClass="TextWatermarkCss" WatermarkText="0306001XXX">
                                                                    </cc1:TextBoxWatermarkExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    padding-left: 5px; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                                    Country
                                                                </td>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    <asp:DropDownList ID="ddlSrchCntry" runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    Alert Type
                                                                </td>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    <asp:RadioButtonList ID="rdlSrchAlertType" RepeatDirection="Horizontal" runat="server" Width="65%">
                                                                        <asp:ListItem Selected="True" Text="Mandatory Test" Value="M"></asp:ListItem>
                                                                        <asp:ListItem Text="Banned" Value="B"></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    Alert From Date
                                                                </td>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    <asp:TextBox ID="txtSADFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                        onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtSADFrmDate"
                                                                        PopupButtonID="txtSADFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                    </cc1:CalendarExtender>
                                                                    <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                                        runat="server" TargetControlID="txtSADFrmDate" WatermarkText="DD/MM/YYYY">
                                                                    </cc1:TextBoxWatermarkExtender>
                                                                </td>
                                                                <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                    border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    Alert To Date
                                                                </td>
                                                                <td style="font-size: small; text-align: left; font-weight: bold; color: #000000;
                                                                    border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                    padding-left: 5px">
                                                                    <asp:TextBox ID="txtSADToDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                                        onPaste="return false"></asp:TextBox>
                                                                    <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtSADToDate"
                                                                        PopupButtonID="txtSADToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                    </cc1:CalendarExtender>
                                                                    <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                                                        runat="server" TargetControlID="txtSADToDate" WatermarkText="DD/MM/YYYY">
                                                                    </cc1:TextBoxWatermarkExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                                    border-width: 1px; border-color: #C0C0C0">
                                                                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                                        OnClick="btnSearch_Click" />
                                                                    &nbsp;&nbsp;&nbsp;
                                                                    <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                                                        OnClick="btnViewAll_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                    <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                                        ExpandedSize="150" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                                        AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                                        ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                                        CollapsedImage="~/Images/Expndmage2.png">
                                    </cc1:CollapsiblePanelExtender>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399;
                                        height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_Div1"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:GridView ID="GV_Alerts" CssClass="mGrid1" EmptyDataText="No Alert(s) is set."
                                    runat="server" PageSize="25" AllowPaging="True" Width="100%" OnRowDataBound="grd_AllNew_RowDataBound"
                                    AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging"
                                    OnSorting="grd_AllNew_Sorting" AllowSorting="True">
                                    <Columns>
                                        <asp:BoundField HeaderText="Product (HS Code)" DataField="HS" />
                                        <asp:BoundField HeaderText="Importer (IE Code)" DataField="IE" />
                                        <asp:BoundField HeaderText="Country" DataField="CT" />
                                        <asp:BoundField HeaderText="Alert Type" DataField="AT" />
                                        <asp:BoundField HeaderText="Start Date" DataField="SD" />
                                        <asp:BoundField HeaderText="End Date" DataField="ED" />
                                        <asp:BoundField HeaderText="Status" DataField="ST" />
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnActFlag" runat="server" Value='<%#Bind("AF")%>' />
                                                <asp:HiddenField ID="hdnID" runat="server" Value='<%#Bind("ID")%>' />
                                                <asp:LinkButton ID="lnkAlerts" Text="Deactivate" runat="server" OnClick="lnkAlerts_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    <EditRowStyle HorizontalAlign="Center" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
