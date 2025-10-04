<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NOC.aspx.cs" Inherits="CUSTOMS_NOC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
    <title>NO OBJECTION CERTIFICATE</title>

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("tbl_1");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);
            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }        
    </script>

    <script src="../JS/JScript.js" type="text/javascript"></script>

</head>
<body>
    <form id="form1" runat="server">
    <div align="center" style="width: 100%; background-color: #CCCCCC">
        <div style="width: 1000px; background-color: #FFFFFF" id="printarea">
            <table width="100%" align="center">
                <tr>
                    <td align="center" style="width: 100%">
                        <asp:Image runat="server" ID="img_head" ImageUrl="~/Images/NOCH.jpg" /><br />
                    </td>
                </tr>
            </table>
            <table style="margin-top: 20px" width="100%" align="center">
                <tr>
                    <td align="center" style="width: 100%; background-color: #3B5998; height: 25px; font-weight: bold;
                        color: #E5E5E5;">
                        NO OBJECTION CERTIFICATE
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <fieldset runat="server" class="login" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend>Commodity Importer Detail(s)</legend>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0">
                                    <td align="left" style="border: 1px solid #C0C0C0; width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Vessel Name
                                    </td>
                                    <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; width: 25%;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_VesselName"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;CHA Name
                                    </td>
                                    <td align="left" style="width: 25%; border-style: solid solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_ChaName"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;Importer IE Code
                                    </td>
                                    <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        width: 25%;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_IECode"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;Importer Name
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_ImporterName"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;Consignment Number
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_AppNo"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;Application Date
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_AppDT"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;Bill of Entry
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_BOE"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;Bill of Entry Date
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label runat="server" ID="lbl_BOEDate"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width: 25%; border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;Import Type
                                    </td>
                                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                                        border-color: #C0C0C0;">
                                        &nbsp;&nbsp;<asp:Label ID="lblImpType" runat="server"></asp:Label>
                                    </td>
                                    <td align="left" colspan="2" style="width: 50%; border-style: none solid solid none;
                                        border-width: 1px; border-color: #C0C0C0; font-weight: bold">
                                        &nbsp;&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:GridView ID="gvDetails" Width="100%" CssClass="mGrid1" runat="server" AutoGenerateColumns="false">
                                            <Columns>
                                                <asp:BoundField HeaderText="Product" DataField="Prd" HeaderStyle-HorizontalAlign="Center" />
                                                <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="7%" ItemStyle-Width="7%" />
                                                <asp:BoundField HeaderText="Description" DataField="ConsDesc" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                                <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <fieldset runat="server" class="login" id="Fieldset34" style="padding-top: 0px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend>No Objection Confirmation</legend>
                            <table>
                                <tr align="left" id="WithSample" runat="server">
                                    <td style="padding-left: 5px;">
                                        <p>
                                            The above mentioned food consignment was sampled under sample no(s) : <strong>&nbsp;
                                                <asp:Label runat="server" ID="lbl_SamplNos"></asp:Label></strong> &nbsp;by Authorised
                                            Officer of FSSAI.</p>
                                        <p>
                                            The Sample (s) was/were analysed by&nbsp; <strong>NABL Accredited Laboratory</strong>&nbsp;,
                                            and the report(s) was/were received by this organization on : &nbsp;<calendarextender
                                                id="cal" runat="server" format="dd/MM/yyyy" popupbuttonid="img_Cal" targetcontrolid="txtDate"><strong><asp:Label 
                                    runat="server" ID="lbl_ReportDate"></asp:Label></strong></calendarextender></p>
                                        <p>
                                            This office has No Objection if this consignment is released from this port as the
                                            result(s) of the analysis shows the samples(s) conform to the specifications prescribed
                                            under the Food Safety and Standards Act,2006 and Regulations made thereunder.
                                        </p>
                                        <p>
                                            This is for your information and necessary action please.</p>
                                        <p>
                                            &nbsp;</p>
                                        <p align="left" style="padding-right: 15px;">
                                        </p>
                                        <p align="right" style="padding-right: 15px;">
                                        </p>
                                    </td>
                                </tr>
                                <tr id="WithOutSample" runat="server">
                                    <td>
                                        <table width="100%" cellpadding="5px" cellspacing="0">
                                            <tr align="left">
                                                <td style="padding-left: 5px;">
                                                    <p>
                                                        This office has No Objection if this consignment is released from this port to the
                                                        specifications prescribed under the Food Safety and Standards Act,2006 and Regulations
                                                        made thereunder.
                                                    </p>
                                                    <br />
                                                    <p>
                                                        This is for your information and necessary action please.</p>
                                                    <br />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
            </table>
            <table width="100%" align="center">
                <tr>
                    <td align="left">
                        <fieldset>
                            <legend>Remarks</legend>
                            <table width="100%" cellpadding="5px" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:Label ID="lbl_Remark" runat="server"></asp:Label>
                                        <br />
                                        <br />
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table style="color: Black;" width="100%">
                            <tr>
                                <td style="width: 30%" valign="bottom">
                                </td>
                                <td style="width: 30%" rowspan="2" valign="bottom" align="center">
                                    Stamp of Organisation
                                </td>
                                <td style="width: 40%" align="right">
                                    <strong>
                                        <asp:Label runat="server" ID="lbl_AOName"></asp:Label></strong>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="bottom">
                                    Date : <strong>
                                        <asp:Label runat="server" ID="lbl_CurrentDT"></asp:Label></strong><br />
                                    <br />
                                    Place of Issue :- <strong>
                                        <asp:Label runat="server" ID="lblPort"></asp:Label></strong>
                                </td>
                                <td align="right">
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <strong>Authorized Officer</strong><br />
                                    _________________________
                                    <br />
                                    (Signature & Stamp)
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <table width="930px">
            <tr>
                <td style="width: 930px;" align="right">
                    <center>
                       <%-- <a href="javascript:void(0);" onclick="javascript:displayHTML(printarea.innerHTML)">
                            <img src="../Images/print1.jpg" width="90px" height="35px" style="border: 0" alt="Big Boat" /></a>
                        <asp:ImageButton runat="server" ToolTip="Click to go back" ID="btn_back" Width="90px"
                            Height="35px" ImageUrl="~/Images/back.jpg" OnClick="btn_back_Click" />--%>
                            
                         <asp:Button runat="server" ID="btn_Print" OnClientClick="javascript:displayHTML(printarea.innerHTML)" CssClass="button" Width="100px" Text="Print NOC"/>
                        <asp:Button OnClick="btn_back_Click" CssClass="button" Width="100" Text="Go Back" runat="server" ToolTip="Click to go back"
                            ID="btn_back" />
                    </center>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
