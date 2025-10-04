<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="CertificateReport.aspx.cs" Inherits="Admin_CertificateReport" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .tdLeft
        {
            text-align: left;
            padding-left: 1%;
            width: 24%;
        }
        .tdRight
        {
            text-align: right;
            padding-right: 1%;
            width: 24%;
        }
        .tabBorder
        {
            width: 100%;
            border: solid 1px black;
            border-right: none;
            border-left: none;
        }
    </style>

    <script type="text/javascript">
        function GetDetails() {

            var radiolist = document.getElementsByName("<%=radAppSubmit.ClientID%>");
            var tabDate = document.getElementById("tabDate");
            var radio = ctl00_ContentMainINSIDE_radAppSubmit.getElementsByTagName("input");
            var txtfromDt = document.getElementById("<%=txtFromDt.ClientID %>");
            var txtToDt = document.getElementById("<%=txtToDt.ClientID %>");
            for (var x = 0; x < radio.length; x++) {
                if (radio[x].type == "radio" && radio[x].checked) {
                    if (x == 4) {
                        tabDate.style.display = "block";
                    }
                    else {

                        tabDate.style.display = "none";
                        txtfromDt.value = "";
                        txtToDt.value = "";
                    }

                }

            }

        }
    </script>

    <asp:ScriptManager ID="ScriptPortSts" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdtPnlPort" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" ID="panel1" Style="cursor: pointer;">
                <div style="font-weight: bold;">
                    <table width="100%" cellpadding="0" cellspacing="0">
                            <tr>
            <td align="center" width="100%" colspan="2" style="color: #E5E5E5; background-color: #3B5998;
                font-weight: bold; font-size: large;">
                NOC/NCC Report
            </td>
        </tr>
                        <tr>
                            <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                Click Here For Search Options
                                <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
            <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                <table width="100%" style="border: solid 1px black; background-color: GrayText; color: White;">
                    <tr>
                        <td style="text-align: center;">
                            <b>Search Criteria</b>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="tabBorder">
                                <tr>
                                    <td class="tdRight">
                                        Port Name
                                    </td>
                                    <td class="tdLeft">
                                        <asp:DropDownList ID="drpPort" runat="server" Width="180px" DataTextField="port_name"
                                            DataValueField="port_id">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="tdRight">
                                        Status
                                    </td>
                                    <td class="tdLeft">
                                        <asp:DropDownList ID="drpAppSts" runat="server" Width="180px">
                                            <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Approved (NOC)" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Rejected (NCC)" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="tabBorder" style="border-top: none; text-align: center;">
                                <tr>
                                    <td align="center">
                                        <asp:RadioButtonList ID="radDate" runat="server" RepeatDirection="Horizontal" Width="320px">
                                            <asp:ListItem Text="Application Submission Date" Value="1" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="NOC/NCC Date" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="tabBorder" style="border-top: none;">
                                <tr>
                                    <td class="tdRight">
                                        Application Submitted in
                                    </td>
                                    <td class="tdLeft" style="width: 72%;">
                                        <asp:RadioButtonList ID="radAppSubmit" runat="server" RepeatDirection="Horizontal"
                                            onclick="GetDetails()">
                                            <asp:ListItem Text="Last fortnight" Value="1" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Last One Month" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Last Three Months" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Last Six Months" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Any Other" Value="5"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table class="tabBorder" id="tabDate" style="border-top: none; display: none;">
                                <tr>
                                    <td class="tdRight">
                                        From
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtFromDt" runat="server" Width="150px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtFromDt"
                                            PopupButtonID="txtFromDt" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>
                                    <td class="tdRight">
                                        To
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtToDt" runat="server" Width="150px" onkeypress="return false;"
                                            onPaste="return false"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtToDt"
                                            PopupButtonID="txtToDt" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center;">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="150px"
                                OnClick="btnSearch_Click" />&nbsp;&nbsp;
                            <asp:Button ID="btnSearchAll" runat="server" Text="Show All" CssClass="button" Width="150px"
                                OnClick="btnSearchAll_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                ExpandedSize="180" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                CollapsedImage="~/Images/Expndmage2.png">
            </cc1:CollapsiblePanelExtender>
            <table width="100%" style="text-align: center;">
                <tr>
                    <td>
                        <CR:CrystalReportViewer ID="CrystalRptCert" runat="server" EnableDatabaseLogonPrompt="False"
                            HasCrystalLogo="False" HasSearchButton="False" ShowAllPageIds="True" ToolbarStyle-BackColor="#336699"
                            DisplayGroupTree="False" HasDrillUpButton="False" HasToggleGroupTreeButton="False"
                            HasViewList="False" ToolbarStyle-Width="775 px" Width="350px" />
                    </td>
                </tr>
            </table>
            <asp:UpdateProgress ID="PageProgressIndicator" runat="server">
                <ProgressTemplate>
                    <div style="height: 400px; width: 400px; position: fixed; left: 450px; top: 350px;">
                        <img src="../Images/ajax-loader.gif" alt="Loading" height="200px" width="200px" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="CrystalRptCert" />
            <%-- <asp:AsyncPostBackTrigger ControlID="CrystalRptCert" />--%>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
