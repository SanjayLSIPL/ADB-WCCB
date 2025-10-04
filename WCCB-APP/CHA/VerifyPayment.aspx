<%@ Page Title="" Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true" CodeFile="VerifyPayment.aspx.cs" Inherits="BOBPGNET_VerifyPayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
       <script type="text/javascript" src="../JS/JScript.js"></script>
     <script type="text/javascript" language="JavaScript">
         function printPageContent(printContainer) {
             var DocumentContainer = document.getElementById("ctl00_MainContent_dvReceipt");
             var WindowObject = window.open('', "PrintWindow", "width=600,height=200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
             WindowObject.document.writeln(DocumentContainer.innerHTML);

             WindowObject.document.close(); WindowObject.focus();
             WindowObject.print(); WindowObject.close();
         }
         //$('#lnk_Home').click(function () {
         //    location.reload();
         //});
    </script>

    <table width="100%" style="" id="tblmain" runat="server">
        <tr>
            <td align="center" style="height: 25px;" class="tagheader">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <div id="dvReceipt" runat="server" width="80%">
                   
                   
                    <table width="600px" align="center">
                        <tr>
                            <td colspan="2">
                                   <table width="100%" cellpadding="0" cellspacing="0" style="table-layout: fixed; border: solid 1px grey;
                                        background-color: #3B5998; font-weight: bold; color: White; height: 25px;">
                                    <tr>
                                        <td colspan="2" class="tagheader" align="center">
                                            <b>Transaction Details</b>
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%" cellpadding="1" cellspacing="2" style="table-layout: fixed; border: solid 1px grey;">
                                         <tr class="row1">
                                        <td style="width: 45%; font-weight: bold; height: 30px;" align="left">
                                            Application ID
                                        </td>
                                        <td style="height: 30px;" align="left">
                                            <asp:Label ID="lblApptID" runat="server"></asp:Label>
                                        </td>
                                    </tr>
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
                                            Merchant Transaction ID
                                        </td>
                                        <td style="width: 25%; height: 30px;" align="left">
                                            <asp:Label ID="lblTxnNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    </table>
                            </td>
                        </tr>
                    </table>
                </div>
                <div id="dvMsg" runat="server" width="80%" style="padding-top:50px;">
                    <table width="600px" align="center">
                        <tr class="row1">
                            
                                      <td colspan="2">
                                <table width="100%" cellpadding="1" cellspacing="2" style="table-layout: fixed; border: solid 1px grey;
                                    height: 25px;">
                                    <tr>
                                        <td colspan="2" class="tagheader" align="center">
                                <span style="color: red; font-size: medium;">
                                    <asp:Label ID="lblMsg" runat="server"></asp:Label></span>
                                            </td></tr></table>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
                   <td align="center" style="font-family: tahoma; font-size: smaller; font-weight: bold;
                color: #000080; height: 22px;">
           <%--      <asp:LinkButton runat="server" ID="lnk_Home" Text="Return Home"  OnClick="lnk_Home_Click" Visible ="true"
                        Font-Names="tahoma" Font-Bold="True" style="color: #3B5998;
                        font-size: x-small; font-family: Tahoma; font-weight: bold" CausesValidation="false"></asp:LinkButton>--%>
                <asp:Button runat="server" ID="lnk_Home" style="cursor:pointer; background:none;" Text="Return For Payment" OnClick="lnk_Home_Click" Visible ="true"
                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" BorderStyle="None" Font-Underline="true" Height="15px"></asp:Button>
                 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <a href="#" onclick="printPageContent(ctl00_MainContent_dvReceipt)" style="color: #3B5998;
                        font-size: x-small; font-family: Tahoma; vertical-align:top; font-weight: bold;">
                <asp:Label ID="lblReceipt" runat="server">Print Receipt
                </asp:Label>     
                 </a>
              
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <%--<asp:LinkButton runat="server" ID="lnk_Pay" Text="Pay" OnClick="lnk_Pay_Click" style="color: #3B5998;
                        font-size: x-small; font-family: Tahoma; font-weight: bold" CausesValidation="false"></asp:LinkButton>--%>
                       <asp:Button runat="server" ID="lnk_Pay" style="cursor:pointer;" Text="Pay" OnClick="lnk_Pay_Click" Visible="false"
                        Font-Size="X-Small"  Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" BorderStyle="None" Font-Underline="true" Height="15px"></asp:Button>
            </td>
        </tr>
        <tr>
            <td align="center" style="font-family: tahoma; font-size: smaller; font-weight: bold;
                color: #000080">
                &nbsp;
            </td>
          
        </tr>
    </table>
     <div id="dverror" runat="server" width="80%" style="padding-top:50px;">
                    <table width="600px" align="center">
                        <tr class="row1">
                            
                                      <td colspan="2">
                                <table width="100%" cellpadding="1" cellspacing="2" style="table-layout: fixed; border: solid 1px grey;
                                    height: 25px;">
                                    <tr>
                                        <td colspan="2" class="tagheader" align="center">
                                <span style="color: red; font-size: medium;">
                                    <asp:Label ID="lblerror" runat="server"></asp:Label></span>
                                            </td></tr></table>
                            </td>
                        </tr>
                        <tr>
                            <td>

                            </td>
                        </tr>
                        <tr>
                            <td align="Center">
                       <asp:Button runat="server" ID="Button1" style="cursor:pointer; background:none;" Text="Return For Payment" OnClick="lnk_Home_Click" Visible ="true"
                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" BorderStyle="None" Font-Underline="true" Height="15px"></asp:Button>
                            </td>
                        </tr>
                    </table>
                </div>
</asp:Content>

