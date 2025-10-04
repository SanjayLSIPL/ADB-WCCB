<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RejectionReport.aspx.cs"
    Inherits="TEST_RejectionReport" Title ="FOOD IMPORT CLEARANCE SYSTEM" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>REJECTION REPORT</title>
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <table width="90%" style="font-family: Trebuchet MS; margin-left: 5%; margin-right: 5%;">
        <thead>
            <tr>
                <td colspan="2">
                    <asp:Image runat="server" ID="img_Header" ImageUrl="~/Images/fssai_header.gif" Width="950px" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <center>
                        <b>REJECTION REPORT OF FOOD IMPORT</b>
                    </center>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <center>
                        <b>FSSAI Authorised Officer</b>
                    </center>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                </td>
            </tr>
        </thead>
        <tbody style="font-size: 14px;">
            <tr>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdLeft">
                    To,
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdLeft">
                    The Asst. Commissioner of Customs
                </td>
            </tr>
            <tr>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table width="100%">
                        <tr>
                            <td class="tdSingle">
                                Subject:&nbsp;<asp:Label ID="lblSubject" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table width="100%">
                        <tr>
                            <td class="tdLeft">
                                Food Article imported by:
                                <asp:Label ID="lblFdImpby" runat="server"></asp:Label>
                            </td>
                            <td class="tdRight">
                                Importer License No:&nbsp;<asp:Label ID="lblImpLicenseNo" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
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
            </tr>
            <tr>
                <td colspan="2">
                    <table width="100%">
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
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table width="100%">
                        <tr>
                            <td class="tdLeft">
                                BE No:
                                <asp:Label ID="lblBENo" runat="server"></asp:Label>
                            </td>
                            <td class="tdRight">
                                Dated:
                                <asp:Label ID="lblBEDt" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table width="100%">
                        <tr>
                            <td class="tdLeft">
                                CHA License No:
                                <asp:Label ID="lblChaLNo" runat="server"></asp:Label>
                            </td>
                            <td>
                                CHA Name:
                                <asp:Label ID="lblCHANm" runat="server"></asp:Label>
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
                    <asp:GridView Width="100%" ID="gridProductDtls" runat="server" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField HeaderText="Product" DataField="Prd" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                            <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:BoundField HeaderText="Description" DataField="ConsDesc" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                            <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdLeft" style="padding-right: 30px;">
                    <p>
                        Sir,
                        <br />
                        <br />
                        &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;The above mentioned food consignment
                        imported by
                        <asp:Label ID="lblImoportedBy" runat="server" Font-Underline="true"></asp:Label>&nbsp;
                        was inspected on
                        <asp:Label ID="lblInspectedOn" runat="server" Font-Underline="true"></asp:Label>&nbsp;
                        by the Authorised Officials of FSSAI.<br />
                        <br />
                        &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;This office requests you to reject
                        the clearance of import of this consignment and not to release it from this port
                        as the result(s) of the inspection/analysis shows that the imported consignment
                        does not confirm to the specifications prescribed under the FSS Act, rules and regulations
                        <br />
                        <br />
                        Remarks:
                        <asp:Label ID="lblRemark" runat="server" Font-Underline="true"></asp:Label><br />
                        <br />
                        &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;This is for your information and
                        necessary action please.<br />
                        <br />
                    </p>
                </td>
            </tr>
            <tr>
                <td colspan="2" class="tdRight">
                    Yours Faithfully,<br />
                    <asp:Label ID="lblSeal" Visible ="false" runat="server"></asp:Label><br />
                    (Name and seal of AO)
                </td>
            </tr>
        </tbody>
    </table>
    </form>
</body>
</html>
