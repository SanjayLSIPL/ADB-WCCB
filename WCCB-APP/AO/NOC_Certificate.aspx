<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NOC_Certificate.aspx.cs"
    Inherits="TEST_NOC" %>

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
        <div id="printArea" style="border: 0px solid #000000; width: 980px; margin-left: 0%;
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
            <table align="center" cellpadding="0" cellspacing="0" border="0" class="tbl" style="font-family: Trebuchet MS;
                background-color: White; margin-left: 0%; margin-right: 0%" width="100%">
                <thead>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Image runat="server" ID="img_Header" ImageUrl="~/Images/InnerFicsnew-mid.gif"
                                Width="980px" />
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
                                <b>NO OBJECTION CERTIFICATE FOR CLEARANCE OF IMPORTED FOOD</b>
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
                            <table cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td class="tdLeftWidth" style="width: 500px; padding-left: -5px;">
                                        NOC No:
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
                        <td colspan="2" style="">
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
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="left" style="width: 50%;" class="tdLeft">
                                        &nbsp;Food Article imported by:
                                        <asp:Label ID="lblFdImpby" runat="server"></asp:Label>
                                    </td>
                                    <td align="right" style="width: 50%; padding-right: 40px;" class="tdRight">
                                        FSSA License No:&nbsp;<asp:Label ID="lblImpLicenseNo" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft" colspan="2">
                            &nbsp
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft" colspan="2">
                            &nbsp;IGM Number:
                            <asp:Label ID="lblIGMNo" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft">
                            &nbsp;Bill of Entry Number:
                            <asp:Label ID="lblBENo" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="padding-right: 40px;" class="tdRight">
                            Dated:
                            <asp:Label ID="lblBEDt" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="" colspan="2">
                            <table cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td align="left" class="tdLeft">
                                        &nbsp;IECode:
                                        <asp:Label ID="lblImpCode" runat="server"></asp:Label>
                                    </td>
                                    <td align="right" style="padding-right: 40px;">
                                        CHA Name:
                                        <asp:Label ID="lblCHANm" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="" colspan="2">
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdLeft">
                            <asp:GridView Width="97%" GridLines="Both" ID="gridProductDtls" BorderColor="Black" BorderWidth="1" runat="server" AutoGenerateColumns="false" OnRowDataBound="gridProductDtls_RowDataBound"
                                CssClass="tbl">
                                <Columns>
                                    <asp:BoundField HeaderText="Product" DataField="Prd" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="25%" ItemStyle-Width="25%">
                                        <HeaderStyle HorizontalAlign="Center" Width="25%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="25%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Sample ID" DataField="SampleID" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="15%">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="15%">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Product(s) as per Bill of Entry" DataField="ConsDesc"
                                        HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%"
                                        ItemStyle-Width="20%">
                                        <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="20%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%">
                                        <HeaderStyle HorizontalAlign="Center" Width="15%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="15%"></ItemStyle>
                                    </asp:BoundField>
                                </Columns>                                
                            </asp:GridView>
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" class="tdLeft" style="padding-right: 35px; text-align: justify;">
                            <p>
                                <%--<br />
                                <br />
                                Sir,
                                <br />
                                <br />
                                <p style="padding-left: 25px;">
                                    The above mentioned food consignment imported by
                                    <asp:Label ID="lblImportedBy" runat="server" Font-Underline="true"></asp:Label>
                                    was inspected on
                                    <asp:Label ID="lblInspectedOn" runat="server" Font-Underline="true"></asp:Label>
                                    by the Authorized Officer of FSSAI.</p>--%>
                               
                            </p>
                            
                             <p style="padding-left: 25px;">
                                    This office has no objection if the product(s) mentioned above is released from
                                    this port as the result(s) of the inspection / analysis shows that the sample(s)
                                    conform to the specification(s) under the FSS Act 2006 and rules and regulations
                                    made thereunder.</p>
                                <p style="padding-left: 25px;">
                                    This is for your information and necessary action please.</p>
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
                            Dated :&nbsp;<asp:Label runat="server" ID="lbl_DT"></asp:Label><br />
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
                            <span>(Name and seal of Authorized Officer)</span>
                            <br />
                            <br />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div align="center" style="width: 100%; background-color: Gray;">
            <asp:Button runat="server" ID="btn_Print" Text="Print NOC" OnClientClick="printPageContent()" />&nbsp;
           <asp:Button runat="server" ID="btn_ListNOC" Text="Go To List Of Issued NOCs" OnClick="btn_ListNOC_Click" />&nbsp;&nbsp;
           <asp:Button runat="server" ID="btn_ListGenNOC" Text="Go To NOC Generation Page" OnClick="btn_ListGenNOC_Click" />&nbsp;&nbsp;
            <asp:Button runat="server" ID="btn_ListRecommNOC" Text="Go To Samples Recommended for NOC" OnClick="btn_ListRecommNOC_Click"/>
        </div>
    </div>
    </form>
</body>
</html>
