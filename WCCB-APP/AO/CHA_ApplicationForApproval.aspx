<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="CHA_ApplicationForApproval.aspx.cs" Inherits="AO_CHA_ApplicationForApproval"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="javascript" type="text/javascript">

        function Velidate() {
            if (document.getElementById("ctl00_ContentMainINSIDE_txtSrchAppID").value == "" && document.getElementById("ctl00_ContentMainINSIDE_drpSrchSourceCountry").selectedIndex == "0" && document.getElementById("ctl00_ContentMainINSIDE_txtSrchFDate").value == "" && document.getElementById("ctl00_ContentMainINSIDE_txtSrchTDate").value == "") {
                alert("Please Select at least one Field.");
                return false;
            }
            else {
                return true;
            }
        }
    </script>

    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="center" width="100%" style="border: 0px solid #808080">
                <tr>
                    <td style="width: 100%;">
                        <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">CHA Registration Application(s) - For Approval</legend>
                            <%--<asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                            <div style="width: 100%;">
                                <asp:Panel runat="server" ID="panel1">
                                    <div style="font-weight: bold;">
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                                    Click Here For Search Options
                                                    <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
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
                                                        <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                            <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                                font-family: Tahoma; font-size: small; font-weight: bold;">
                                                                CHA License No.
                                                            </td>
                                                            <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                                border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtChaLicenseNo" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                                    runat="server" TargetControlID="txtChaLicenseNo" WatermarkText="AAACL1251FCHXXX">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <%--<td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: none solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Valid Upto
                                                    </td>--%>
                                                            <td colspan="2" style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <%--<asp:TextBox ID="txtValidDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox><cc1:CalendarExtender ID="Calendarextender1"
                                                                runat="server" TargetControlID="txtValidDate" PopupButtonID="txtValidDate" PopupPosition="BottomRight"
                                                                Format="dd/MM/yyyy">
                                                            </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtValidDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>--%>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                CHA License Applied From Date
                                                            </td>
                                                            <td style="font-weight: bold; font-size: small; color: #000000; text-align: left;
                                                                border-style: none solid solid none; border-color: #C0C0C0; border-width: 1px;
                                                                padding-left: 5px;">
                                                                <asp:TextBox ID="txtAppliedFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                    onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                <%-- <asp:Image ID="img_CalFrom" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter From Date." />--%>
                                                                <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtAppliedFrmDate"
                                                                    PopupButtonID="txtAppliedFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                </cc1:CalendarExtender>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                                    runat="server" TargetControlID="txtAppliedFrmDate" WatermarkText="DD/MM/YYYY">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                CHA License Applied To Date
                                                            </td>
                                                            <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                <asp:TextBox ID="txtAppliedToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                    onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                                <cc1:CalendarExtender ID="Calendarextender4" runat="server" TargetControlID="txtAppliedToDate"
                                                                    PopupButtonID="txtAppliedToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                </cc1:CalendarExtender>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                                    runat="server" TargetControlID="txtAppliedToDate" WatermarkText="DD/MM/YYYY">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="font-weight: bold; font-size: small; color: #000000; border-style: none solid solid solid;
                                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                Date Of Issue From Date
                                                            </td>
                                                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                <asp:TextBox ID="txtDateOfIssueFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                    onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                                <cc1:CalendarExtender ID="Calendarextender2" runat="server" TargetControlID="txtDateOfIssueFrmDate"
                                                                    PopupButtonID="txtDateOfIssueFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                </cc1:CalendarExtender>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                                    runat="server" TargetControlID="txtDateOfIssueFrmDate" WatermarkText="DD/MM/YYYY">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                Date Of Issue To Date
                                                            </td>
                                                            <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                                padding-left: 5px">
                                                                <asp:TextBox ID="txtDateOfIssueToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                    onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                                <cc1:CalendarExtender ID="Calendarextender3" runat="server" TargetControlID="txtDateOfIssueToDate"
                                                                    PopupButtonID="txtDateOfIssueToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                </cc1:CalendarExtender>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                                    runat="server" TargetControlID="txtDateOfIssueToDate" WatermarkText="DD/MM/YYYY">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                                border-width: 1px; border-color: #C0C0C0">
                                                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                                    OnClick="btnSearch_Click" />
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
                            <asp:GridView ID="GVAppDetailOnline" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                AllowPaging="true" PageSize="10" EmptyDataText="There are no records available.."
                                EmptyDataRowStyle-HorizontalAlign="Center" PagerSettings-Mode="Numeric" 
                                AllowSorting="True" onsorting="GVAppDetailOnline_Sorting">
                                <EmptyDataRowStyle HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CHA License No." HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="CHA_LicenceNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLicenceNo" runat="server" Text='<%#Bind("CHA_LicenceNo") %>'></asp:Label>
                                            <asp:HiddenField ID="hdnLicenceNo" runat="server" Value='<%#Bind("CHA_LicenceNo") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Custom House Agent" DataField="ComapnyName" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="ComapnyName"/>
                                    <asp:BoundField HeaderText="Issue Location" DataField="IssueLocation" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="IssueLocation"/>
                                    <asp:BoundField HeaderText="Date Of Issue" DataField="DtofIssue" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="DtofIssue"/>
                                    <asp:BoundField HeaderText="Valid Upto" DataField="ValidUpto" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="ValidUpto" />
                                    <asp:BoundField HeaderText="Mobile No." DataField="Mbno" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" />
                                    <asp:BoundField HeaderText="Applied Date" DataField="Appdt" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="Appdt"/>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkProcess" ToolTip="Click To Process Application." runat="server"
                                                Text="Process" OnClick="lnkProcess_Click" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="True" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                            <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
