<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NCC_Certificate.aspx.cs"
    Inherits="TEST_RejectionReport" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>REJECTION REPORT</title>
    

    <script type="text/javascript">

        function printPageContent() {

            var DocumentContainer = document.getElementById("printArea");
            var WindowObject = window.open('', "PrintWindow", "width=1100,height=1200,top=200,left=200,right=100,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }

        //      function ToGenerateConfirm()
        //        {
        //           var answer = confirm("Leave tizag.com?")
        //	if (answer){ alert("Bye bye!")}else{}
        //        }
    </script>

</head>
<body style="background-color: Gray; margin: auto;">
    <form id="form1" style="background-color: Gray;" runat="server">

    <div style="width: 100%; background-color: Gray;" align="center">



        <div id="printArea" style="border: 1px solid #808080; width: 980px; margin-left: 0%;
            margin-right: 0%;">
	<style type="text/css">
        .tdLeft
        {
            padding-left: 40px;
        }
        .tdRight
        {
            text-align: right;
            padding-right: 30px;
        }
        .tdLeftWidth
        {
            padding-left: 40px;
            width: 330px;
        }
        .tdSingle
        {
            padding-left: 40px;
            padding-right: 30px;
        }
        span
        {
            font-weight: bold;
        }
        .tbl
        {
            border: 2px solid #000000;
        }
    </style>
            <table align="center" cellpadding="0" cellspacing="0" class="tbl" style="font-family: Trebuchet MS;
                background-color: White; margin-left: 0%; margin-right: 0%" width="975px">
                <thead>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Image runat="server" ID="img_Header" ImageUrl="~/Images/InnerFicsnew-mid.gif"
                                Width="980px" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="font-family: 'Trebuchet MS'; font-size: 18px; font-weight: bold;
                            text-decoration: underline">
				<br />
                            <br />
				<br />
                            <br />
                            <center>
                                <b>REJECTION REPORT OF FOOD IMPORT</b>
                            </center>
                        </td>
                    </tr>
                    <%--<tr>
                        <td colspan="2">
                            <center>
                                <b>FSSAI Authorised Officer</b>
                            </center>
                        </td>
                    </tr>--%>                    
                </thead>
                <tbody style="font-size: 14px;">
                    <tr>
                        <td colspan="2">
			 <br />
                            <br />
                            <br />
                            <table width="100%">
                                <%-- <tr>
                                    <td class="tdRight" colspan="2">
                                        Date :
                                        <asp:Label ID="lblDate" runat="server"></asp:Label>
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td class="tdLeftWidth" style="padding-left: -5px;">
                                        NCC No:
                                        <asp:Label ID="lblNocNumber" runat="server"></asp:Label>
                                        <br />
                                        Port of Entry/Location:
                                        <asp:Label ID="lblPortEntry" runat="server" Font-Size="14px"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdLeft">
                            <br />
                            To,
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdLeft">
                            The Deputy Commissioner of Customs /Asst.Commissioner of Customs
                            <br />
                            <asp:Label ID="Lbl_PortEntry" runat="server" Font-Size="14px"></asp:Label>
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <%--<tr>
                        <td colspan="2">
                            <table width="100%">
                                <tr>
                                    <td class="tdSingle">
                                        Subject:&nbsp;<asp:Label ID="lblSubject" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>--%>
                    <tr>
                        <td class="tdLeft">
                            Food Article imported by:
                            <asp:Label ID="lblFdImpby" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 50%; padding-right: 40px;" class="tdRight">
                            FSSA License No:&nbsp;<asp:Label ID="lblLicenseNo" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <%--<tr>
                        <td colspan="2">
                            <table width="100%">
                                <tr>
                                    <td class="tdSingle">
                                        Vessel Name:
                                        <asp:Label ID="lblVesselNm" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>--%>
                    <tr>
                        <td class="tdLeft" colspan="2">
                            &nbsp
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft" colspan="2">
                            IGM Number:
                            <asp:Label ID="lblIGMNo" runat="server"></asp:Label>
                        </td>
                        <%-- <td class="tdRight">
                                Dated:
                                <asp:Label ID="lblIGMDt" runat="server"></asp:Label>
                            </td>--%>
                    </tr>
                    <tr>
                        <td class="tdLeft">
                            Bill of Entry Number:
                            <asp:Label ID="lblBENo" runat="server"></asp:Label>
                        </td>
                        <td class="tdRight">
                            Dated:
                            <asp:Label ID="lblBEDt" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft">
                            IECode:&nbsp;<asp:Label ID="lblImpLicenseNo" runat="server"></asp:Label>
                            <%--CHA License No:
                                        <asp:Label ID="lblChaLNo" runat="server"></asp:Label>--%>
                        </td>
                        <td class="tdRight">
                            CHA Name:
                            <asp:Label ID="lblCHANm" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdLeft">
                            <br /> 
                           <br />
                            <asp:GridView Width="97%" ID="gridProductDtls" runat="server" AutoGenerateColumns="false" OnRowDataBound="gridProductDtls_RowDataBound"
                                CssClass="tbl">
                                <Columns>
                                    <asp:BoundField HeaderText="Product" DataField="Prd" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                          <asp:BoundField HeaderText="Sample ID" DataField="SampleID" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                    <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                    <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    <asp:BoundField HeaderText="Product (s) as per Bill of Entry" DataField="ConsDesc"
                                        HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%"
                                        ItemStyle-Width="20%" />
                                    <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                </Columns>
                            </asp:GridView>
                            <br /> 
                           <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdLeft" style="padding-right: 30px;">
                            <p>
                                <%--Sir,
                                <br />
                                <br />--%>
                                <%--<p style="padding-left: 25px;" visible="false">
                                    The above mentioned food consignment imported by
                                    <asp:Label ID="lblImoportedBy" runat="server" Font-Underline="true"></asp:Label>&nbsp;
                                    was inspected on
                                    <asp:Label ID="lblInspectedOn" runat="server" Font-Underline="true"></asp:Label>&nbsp;
                                    by the Authorized Officer of FSSAI.</p>--%>
                                <p style="padding-left: 25px;">
                                    This office is not in a position to issue NOC of the product(s) mentioned above
                                    as the result(s) of the inspection / analysis shows that the sample(s) do not conform
                                    to the specification(s) under the FSS Act 2006, and rules and regulations made thereunder.</p>
                                <%--<p style="padding-left: 25px;">
                                    Remarks:
                                        <asp:Label ID="lblRemark" runat="server" Font-Underline="true"></asp:Label></p>--%>
                                <p style="padding-left: 25px;">
                                    This is for your information and necessary action please.</p>
                            </p>
                            <p style="padding-left: 25px;">
                            Remark: <asp:Label ID="lblRemark" runat="server"></asp:Label>
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft">
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
			    <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <p style="padding-left: 25px;">
                                Dated :&nbsp;<asp:Label runat="server" ID="lbl_DT"></asp:Label>
                            </p>
                            <br />
                            <br />
                        </td>
                        <td class="tdRight">
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
			    <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <span>(Name and seal of Authorized Officer)</span>
                            <br />
                            <br />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div align="center" style="width: 100%; background-color: Gray;">
            <asp:Button runat="server" ID="btn_Print" Text="Print NCC" OnClientClick="printPageContent()" />&nbsp;&nbsp;
<%--            <asp:Button runat="server" ID="btn_ListNC" Text="Go To List Of Issued NCCs" OnClick="btn_ListNOC_Click" />&nbsp;&nbsp;
            <asp:Button runat="server" ID="btn_ListGenNOC" Text="Go To NOC Generation Page" OnClick="btn_ListGenNOC_Click" />
            <asp:Button runat="server" ID="btn_ListGenNCC" Text="Go To NCC Generation Page" OnClick="btn_ListGenNCC_Click" />
            <asp:Button runat="server" ID="btn_Confirm" Text="To Generate Confirm Certificate"
                OnClientClick="return confirm('Are you sure to convert this non confirm cerificate to confirm cerificate ?');"
                OnClick="btn_Confirm_Click" />--%>
        </div>
    </div>
    </form>
</body>
</html>
