<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PNOC_Certificate.aspx.cs"
    Inherits="PNOC_Certificate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>NO OBJECTION CERTIFICATE</title>

    <script type="text/javascript">

        function printPageContent() {

            var DocumentContainer = document.getElementById("printArea");
            var WindowObject = window.open('', "PrintWindow", "width=1100,height=1200,top=200,left=100,right=100,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }

    </script>

</head>
<body style="background-color: Gray; margin: auto;">
    <form id="form1" style="background-color: Gray;" runat="server">

        <div style="width: 100%; background-color: Gray;" align="center">
            <div id="printArea" style="border: 0px solid #000000; width: 980px; margin-left: 0%; margin-right: 0%;">
                <style type="text/css">
                    .tdLeft {
                        padding-left: 40px;
                    }

                    .tdRight {
                        text-align: right;
                        padding-right: 30px;
                    }

                    .tdLeftWidth {
                        padding-left: 40px;
                        width: 330px;
                    }

                    .tdSingle {
                        padding-left: 40px;
                        padding-right: 30px;
                    }
                    /*span
                {
                    font-weight: bold;
                }*/
                    .tbl {
                        border: 2px solid #000000;
                    }
                </style>
                <table align="center" cellpadding="0" cellspacing="0" border="0" class="tbl" style="font-family: Trebuchet MS; background-color: White; margin-left: 0%; margin-right: 0%"
                    width="100%">
                    <thead>
                        <tr>
                            <td colspan="2" align="center">
                                <asp:Image runat="server" ID="img_Header" ImageUrl="~/Images/InnerFicsnew-mid.gif"
                                    Width="980px" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="font-family: 'Trebuchet MS'; font-size: 18px; font-weight: bold; text-decoration: underline">
                                <br />
                                <br />
                                <br />
                                <br />
                                <center>
                                    <b>PROVISIONAL NO OBJECTION CERTIFICATE FOR CLEARANCE OF IMPORTED FOOD</b>
                                </center>
                            </td>
                        </tr>
                    </thead>
                    <tbody style="font-size: 14px;">
                        <tr>
                            <td colspan="2" style="line-height: 25px;">
                                <br />
                                <br />
                                <br />




                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                                <asp:Label ID="lblPortAdd" runat="Server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" class="tdRight">
                                <br />
                                Date: <b>
                                    <asp:Label ID="lblPNOCDate" runat="server"></asp:Label></b>
                            </td>
                        </tr>

                        <tr>
                            <td colspan="2" class="tdLeft">
                                <br />
                                To,
                            </td>
                        </tr>
                        <%--                    <tr>
                        <td colspan="2" class="tdLeft">
                           
                            <br />
                            <b><asp:Label ID="lblComName" runat="server" Font-Size="14px"></asp:Label></b><br />
                            <b><asp:Label ID="lblCompanyAddess" runat="server" Font-Size="14px"></asp:Label></b>
                            <br />
                            <br />
                    </td>
                    </tr>--%>
                        <tr>
                            <td colspan="2" class="tdLeft">The Deputy Commissioner of Customs /Asst.Commissioner of Customs
                            <br />
                                <b>
                                    <asp:Label ID="Lbl_PortEntry" runat="server" Font-Size="14px"></asp:Label></b>
                                <br />
                                <br />

                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <b>SUBJECT</b>:- Issue of Provisional No Objection Certificate No.
                           <b>
                               <asp:Label ID="lblNocNumber" runat="server"></asp:Label></b>
                                <br />
                                <br />

                            </td>
                        </tr>



                        <tr>
                            <td colspan="2" class="tdLeft" style="padding-right: 35px; text-align: justify;">
                                <p>
                                    <br />
                                    <br />
                                    Sir,
                                </p>

                                <p style="padding-left: 25px;">
                                    Please refer to bill of entry no.<b>
                                        <asp:Label ID="lblBENo" runat="server"></asp:Label>&nbsp;</b> dated <b>
                                            <asp:Label ID="lblBEDt" runat="server"></asp:Label>&nbsp;</b>regarding issue of 
                                    NOC for the item <b>
                                        <asp:Label ID="lblPrdDesc" runat="server"></asp:Label></b>.
                                  Provisional NOC in respect of the above said items is issued as per FSS Act 2006 & Rules; Regulations 2011 extended guidelines issued from time to time.<br />
                                    <br />
                                    The consignee may be allowed to take out the <b>above mentioned</b> item on the above mentioned bill of entry from bonded warehouse.<br />
                                    <br />
                                    The consignee has agreed to release the goods in the market <u>after receipt of quality report</u> from laboratory and Final NOC from FSSAI. On failure at lab report, consignee has agreed to recall the ENTIRE shipment for further process as directed by this office failing which the consignee forfeits the right to any future Provisional NOC.
                                </p>

                            </td>
                        </tr>
                        <tr>
                            <td class="tdLeft"></td>
                            <td class="tdRight">

                                <br />
                                <br />

                                <strong>Yours faithfully
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                                </strong>
                                <br />
                                Authorized Officer<br />
                                Food Import Clearance Division<br />
                                Food Safety and Standards Authority of India<br />
                                <br />
                                <br />
                                <br />
                                <br />
                            </td>
                        </tr>

                    </tbody>
                </table>
            </div>
            <div align="center" style="width: 100%; background-color: Gray;">
                <asp:Button runat="server" ID="btn_Print" Text="Print PNOC" OnClientClick="printPageContent()" />&nbsp;
            <asp:Button runat="server" ID="btn_ListPNOC" Text="Go To List Of Issued PNOCs" OnClick="btn_ListPNOC_Click" />&nbsp;&nbsp;
           <asp:Button runat="server" ID="btn_ListNOC" Text="Go To List Of Issued NOCs" OnClick="btn_ListNOC_Click" />&nbsp;&nbsp;
            <asp:Button runat="server" ID="btn_ListNCC" Text="Go To List Of Issued NCCs" OnClick="btn_ListNCC_Click" />&nbsp;&nbsp;
            <asp:Button runat="server" ID="btn_ListGenNOC" Text="Go To NOC Generation Page" OnClick="btn_ListGenNOC_Click" Visible="false" />
            </div>
        </div>
    </form>
</body>
</html>
