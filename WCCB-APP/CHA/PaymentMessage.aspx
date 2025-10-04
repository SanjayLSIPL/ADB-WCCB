<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="PaymentMessage.aspx.cs" Inherits="CHA_PaymentMessage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script type="text/javascript" src="../JS/JScript.js"></script>

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_ContentMainINSIDE_tblReceipt");
            var WindowObject = window.open('', "PrintWindow", "width=600,height=200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);

            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }
    </script>

    <table width="100%">
        <tr>
            <td align="center" style="height: 25px;">
                <fieldset runat="server" id="Fieldset7" class="login">
                    <legend>Payment Submitted Successfully.</legend>
                    <div id="tblReceipt" runat="server" width="80%">
                        <table width="600px" align="center">
                            <tr>
                                <td colspan="2">
                                    <table width="100%" cellpadding="0" cellspacing="0" style="table-layout: fixed; border: solid 1px grey;
                                        background-color: #3B5998; font-weight: bold; color: White; height: 25px;">
                                        <tr>
                                            <td colspan="4" align="center">
                                                Payment Receipt
                                            </td>
                                        </tr>
                                    </table>
                                    <table width="100%" id="MainTble" runat="server" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td style="font-weight: bold; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                font-size: 9pt; height: 25px;">
                                                Application ID
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblAppID" runat="server"></asp:Label>
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                Date of Payment
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblDatePayment" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                Total Sample
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblSample" runat="server"></asp:Label>
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                Total Amount (INR)
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblTotAmt" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                DD Reference ID
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblTranjuction" runat="server"></asp:Label>
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                Payment Made By
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lbl_by" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                B/E No.
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lbl_BOE" runat="server"></asp:Label>
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                B/E Date
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lbl_BOED" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                Importer Name
                                            </td>
                                            <td  style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblImporterName" runat="server"></asp:Label>
                                            </td>
                                           <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                             Service Tax Amount
                                            </td>
                                            <td style="font-weight: bold; text-align: left; border-style: none solid solid none;
                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-size: 9pt;
                                                height: 25px;">
                                                <asp:Label ID="lblTxAmnt" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                                font-weight: bold; text-align: center; padding-left: 5px; font-size: 8pt; height: 25px;
                                                color: Black;" colspan="4">
                                                Amount Rs.
                                                <asp:Label ID="lblamt" runat="server"></asp:Label>
                                                against application no
                                                <asp:Label ID="lblcid" runat="server"></asp:Label>
                                                as analysis fee for the analysis of
                                                <asp:Label ID="lblsmpls" runat="server"></asp:Label>
                                                Samples on the date
                                                <asp:Label ID="lbldt" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                                font-weight: bold; text-align: left; padding-left: 5px; font-size: 7pt; height: 25px;
                                                color: Black;" colspan="4">
                                                Disclaimer : This payment receipt is valid only after demand draft is received and
                                                acknowledged by <asp:Label ID="lblAckBy" runat="server"></asp:Label> 
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                        <asp:Label ID="lblNoRecord" runat="server" Visible="false"></asp:Label>
                    </div>
                    <%--<asp:LinkButton runat="server" ID="lnkPrint" Text="Print Receipt" OnClientClick="javascript:displayInnerHTML(ctl00_ContentMainINSIDE_tblReceipt.innerHTML)"
                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>--%>
                    <a href="#" onclick="printPageContent(ctl00_ContentMainINSIDE_tblReceipt)" style="color: #3B5998;
                        font-size: x-small; font-family: Tahoma; font-weight: bold">Print Receipt</a>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton runat="server" ID="lnk_Home" Text="Return Home" OnClick="lnk_Home_Click"
                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
