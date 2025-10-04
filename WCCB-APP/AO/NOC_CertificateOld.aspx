<%@ Page Language="C#" AutoEventWireup="true" Inherits="FSSAI_AO_NOC_CertificateOld"
    CodeFile="NOC_CertificateOld.aspx.cs" ViewStateEncryptionMode="Always" MaintainScrollPositionOnPostback="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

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

    <title>No Objection Certificate</title>
</head>
<body>
    <form id="form1" runat="server">
    <div align="center" style="margin-left: auto; margin-right: auto; width: 100%;">
        <div id="printarea">
            <link href="../Css/style.css" media="all" rel="stylesheet" type="text/css" />
            <link href="../Css/Gridstyle.css" media="all" rel="stylesheet" type="text/css" />
            <link href="../Css/styleNew.css" media="all" rel="stylesheet" type="text/css" />
            <table width="930px" runat="server" id="tbl_1" style="border: solid 1px gray;">
                <tr>
                    <td align="center">
                        <asp:Image runat="server" ID="img_head" ImageUrl="~/Images/NOCH.jpg" /><br />
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td align="center" style="height: 25px;" class="tagheader">
                        NO OBJECTION CERTIFICATE
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table width="250px" border="0" cellpadding="0" cellspacing="0" style="border: 1px solid #a1d1ea;">
                            <tr>
                                <td height="25" class="tagheader">
                                    Commodity Importer Detail(s)
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" cellpadding="5px" cellspacing="0" style="border: 1px solid #a1d1ea;
                            padding-left: 5px;">
                            <tr class="row1" style="height: 25px;">
                                <td align="left" class="labelDisplay" style="border-width: 1px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                    Vessel Name
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    <asp:Label runat="server" ID="lbl_VesselName"></asp:Label>
                                </td>
                                <td align="left" class="labelDisplay" style="border-width: 1px; padding-left: 5px;
                                    border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    CHA Name
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid;">
                                    <asp:Label runat="server" ID="lbl_ChaName"></asp:Label>
                                </td>
                            </tr>
                            <tr class="row2" style="height: 25px;">
                                <td align="left" class="labelDisplay" style="border-width: 1px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                    Importer IE Code
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    <asp:Label runat="server" ID="lbl_IECode"></asp:Label>
                                </td>
                                <td align="left" class="labelDisplay" style="border-width: 1px; padding-left: 5px;
                                    border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    Importer Name
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid;">
                                    <asp:Label runat="server" ID="lbl_ImporterName"></asp:Label>
                                </td>
                            </tr>
                            <tr class="row1" style="height: 25px;">
                                <td align="left" class="labelDisplay" style="border-width: 1px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                    Application Number
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    <asp:Label runat="server" ID="lbl_AppNo"></asp:Label>
                                </td>
                                <td align="left" class="labelDisplay" style="border-width: 1px; padding-left: 5px;
                                    border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    Application Date
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid;">
                                    <asp:Label runat="server" ID="lbl_AppDT"></asp:Label>
                                </td>
                            </tr>
                            <tr class="row2" style="height: 25px;">
                                <td align="left" class="labelDisplay" style="border-width: 1px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                    Bill of Entry
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    <asp:Label runat="server" ID="lbl_BOE"></asp:Label>
                                </td>
                                <td align="left" class="labelDisplay" style="border-width: 1px; padding-left: 5px;
                                    border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    Bill of Entry Date
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid;">
                                    <asp:Label runat="server" ID="lbl_BOEDate"></asp:Label>
                                </td>
                            </tr>
                            <tr class="row2" style="height: 25px;">
                                <td align="left" class="labelDisplay" style="border-width: 1px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                    Import Type
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    <asp:Label ID="lblImpType" runat="server"></asp:Label>
                                </td>
                                <td align="left" class="labelDisplay" style="border-width: 1px; padding-left: 5px;
                                    border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                    &nbsp;
                                </td>
                                <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                    width: 25%; border-bottom-style: solid;">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr class="row1" style="height: 25px;">
                                <td align="left" style="border-right: 1px solid #a1d1ea; border-bottom: 1px solid #a1d1ea;
                                    padding-left: 5px; border-left-color: #a1d1ea; border-left-width: 1px; border-top-color: #a1d1ea;
                                    border-top-width: 1px;" colspan="4">
                                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="mGrid">
                                        <Columns>
                                            <asp:BoundField HeaderText="Product(s)" DataField="Prd" />
                                            <asp:BoundField HeaderText="IGM Number" DataField="IGM" />
                                            <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" />
                                            <asp:BoundField HeaderText="Mode" DataField="Mode" />
                                            <asp:BoundField HeaderText="Consignment Description" DataField="ConsDesc" />
                                            <asp:BoundField HeaderText="Source Country" DataField="SrcCntry" />
                                            <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table width="250px" border="0" cellpadding="0" cellspacing="0" style="border: 1px solid #a1d1ea;">
                            <tr>
                                <td height="25" class="tagheader">
                                    No Objection Confirmation
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%" cellpadding="5px" cellspacing="0" style="border: 1px solid #a1d1ea;
                            padding-left: 5px;">
                            <tr align="left" id="WithSample" runat="server">
                                <td style="padding-left: 5px;">
                                    <br />
                                    <p>
                                        The above mentioned food consignment was sampled under sample no(s): <strong>
                                            <asp:Label runat="server" ID="lbl_SamplNos"></asp:Label></strong> &nbsp;by Authorised
                                        Officer of FSSAI.</p>
                                    <br />
                                    <p>
                                        The Sample (s) was/were analysed by&nbsp; <strong>
                                            <%--<asp:Label runat="server" ID="lbl_LabName"></asp:Label>--%>NABL Accredited Laboratory</strong>&nbsp;,
                                        and the report(s) was/were received by this organization on:<calendarextender id="cal"
                                            runat="server" format="dd/MM/yyyy" popupbuttonid="img_Cal" targetcontrolid="txtDate"><strong><asp:Label 
                                    runat="server" ID="lbl_ReportDate"></asp:Label></strong></calendarextender></p>
                                    <br />
                                    <p>
                                        This office has No Objection if this consignment is released from this port as the
                                        result(s) of the analysis shows the samples(s) conform to the specifications prescribed
                                        under the Food Safety and Standards Act,2006 and Regulations made thereunder.
                                    </p>
                                    <br />
                                    <p>
                                        This is for your information and necessary action please.</p>
                                    <br />
                                    <p>
                                        &nbsp;</p>
                                    <p align="left" style="padding-right: 15px;">
                                    </p>
                                    <p align="right" style="padding-right: 15px;">
                                        <br />
                                    </p>
                                </td>
                            </tr>
                            <tr id="WithOutSample" runat="server">
                                <td>
                                    <table width="100%" cellpadding="5px" cellspacing="0" style="border: 1px solid #a1d1ea;
                                        padding-left: 5px;">
                                        <tr align="left">
                                            <td style="padding-left: 5px;">
                                                <p>
                                                    &nbsp;</p>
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
                            <tr>
                                <td align="left">
                                    <table width="250px" border="0" cellpadding="0" cellspacing="0" style="border: 1px solid #a1d1ea;">
                                        <tr>
                                            <td height="25" class="tagheader">
                                                Remarks
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table width="100%" cellpadding="5px" cellspacing="0" style="border: 1px solid #a1d1ea;
                                        padding-left: 5px;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbl_Remark" runat="server"></asp:Label>
                                                <br />
                                                <br />
                                                <br />
                                                <br />
                                                <br />
                                                <br />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table width="100%">
                                        <tr>
                                            <td style="width: 30%" valign="bottom">
                                            </td>
                                            <td style="width: 30%" rowspan="2" valign="bottom" align="center">
                                                Stamp of Organisation
                                            </td>
                                            <td style="width: 40%" align="right">
                                                <%--   Name of authorised officer--%>
                                                <strong>
                                                    <asp:Label runat="server" ID="lbl_AOName"></asp:Label></strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="bottom">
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
                                                _________________________________________
                                                <br />
                                                (Signature & Stamp)
                                                <br />
                                            </td>
                                        </tr>
                                    </table>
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
                        <a href="javascript:void(0);" onclick="javascript:displayHTML(printarea.innerHTML)">
                            <img src="../Images/print1.jpg" width="90px" height="35px" style="border: 0" /></a>
                        <asp:ImageButton runat="server" ToolTip="Click to go back" ID="btn_back" Width="90px"
                            Height="35px" ImageUrl="~/Images/back.jpg" OnClick="btn_back_Click" />
                    </center>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
