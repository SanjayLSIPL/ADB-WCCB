<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentMessage_SP.aspx.cs" MasterPageFile="~/SiteOuter.master"
    Inherits="FBO_PaymentMessage" %>
    
<asp:Content ContentPlaceHolderID="MainContent" ID="ContentPaymentMessage" runat="server">

    <script type="text/javascript" src="../JS/JScript.js"></script>

    <table width="100%">
        <tr>
            <td align="center" style="height: 25px;" class="tagheader">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <div id="tblReceipt" runat="server" width="80%">
                    <link href="../Css/style_elife1.css" rel="stylesheet" type="text/css" />
                    <table width="600px" align="center">
                        <tr>
                            <td colspan="2">
                                 <table width="100%" cellpadding="0" cellspacing="0" style="table-layout: fixed; border: solid 1px grey;
                                        background-color: #3B5998; font-weight: bold; color: White; height: 25px;">
                                    <tr>
                                        <td colspan="2" class="tagheader" align="center">
                                            Transaction Details
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%" cellpadding="1" cellspacing="2" style="table-layout: fixed; border: solid 1px grey;">
                                         <%-- <tr>
                                        <td style="width: 45%; font-weight: bold; height: 30px;" align="left">
                                            Application ID
                                        </td>
                                        <td style="height: 30px;" align="left">
                                            <asp:Label ID="lblApptID" runat="server"></asp:Label>
                                        </td>
                                    </tr>--%>
                                    <tr class="row1">
                                        <td style="width: 45%; font-weight: bold; height: 30px;" align="left">
                                            Reference ID
                                        </td>
                                        <td style="height: 30px;" align="left">
                                            <asp:Label ID="lblRefidID" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr class="row2">
                                        <td style="width: 25%; font-weight: bold; height: 30px;" align="left">
                                            Transaction Status
                                        </td>
                                        <td style="width: 25%; height: 30px;" align="left">
                                            <asp:Label ID="lblTxnStatus" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr class="row1">
                                        <td style="width: 25%; font-weight: bold; height: 30px;" align="left">
                                            Merchant Transaction ID</td>
                                        <td style="width: 25%; height: 30px;" align="left">
                                            <asp:Label ID="lblTxnNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td align="center" valign="top" style="font-family: tahoma; font-size: smaller; font-weight: bold;
                color: #000080; height: 25px;">
                  <asp:Button runat="server" ID="lnk_Home" style="cursor:pointer;background:none;" Text="Go to Home" OnClick="lnk_Home_Click" Visible ="true"
                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" BorderStyle="None" Font-Underline="true" Height="15px"></asp:Button>
                <%--<asp:LinkButton runat="server" ID="lnk_Home" Text="Return Home" style="color: #3B5998;
                        font-size: x-small; font-family: Tahoma; font-weight: bold"  OnClick="lnk_Home_Click" CausesValidation="false"></asp:LinkButton>--%>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
               <a href="#"  style="color: #3B5998; font-size: x-small; font-family: Tahoma; font-weight: bold"  onclick="javascript:displayInnerHTML(ctl00_ContentPlaceHolderMain_tblReceipt.innerHTML)">
               Print Receipt</a>
            </td>
        </tr>
        <tr>
            <td align="center" style="font-family: tahoma; font-size: smaller; font-weight: bold;
                color: #000080">
                &nbsp;
            </td>
        </tr>
    </table>
   </asp:Content>
