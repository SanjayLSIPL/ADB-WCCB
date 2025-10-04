<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LabTestedReport.aspx.cs"
    Inherits="Labs_LabTestedReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>FOOD IMPORT CLEARENCE SYSTEM</title>
    <%-- <link href="../CSS/default.css" rel="stylesheet" type="text/css" />--%>
    <%-- <link href="../CSS/ieonly.css" rel="stylesheet" type="text/css" />--%>
    <%-- <link href="../CSS/menu.css" rel="stylesheet" type="text/css" />--%>
    <%--<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />--%>
    <%-- <link href="../CSS/Menustyle.css" rel="stylesheet" type="text/css" />--%>
    <style>
        .mGridP
        {
            width: 100%;
            background-color: #fff;
            margin: 5px 0 10px 0;
            border: solid 1px #000000;
            border-collapse: collapse;
        }
        .mGridP td
        {
            padding: 2px;
            border: solid 1px #000000;
            color: #000000;
            font-family: Trebuchet MS; /*font-weight: bold;*/
            font-size: smaller;
        }
        .mGridP th
        {
            padding: 4px 2px;
            color: #000000;
            border-left: solid 1px #000000;
            font-size: 0.9em;
        }
    </style>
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
<body>
    <form id="form1" runat="server">
    <div style="width: 90%; margin-left: 5%; margin-right: 5%;" visible="false">
        <table width="100%">
            <tr>
                <td align="right">
                    <asp:LinkButton ID="lnkBtnExport" runat="server" Visible="false" Text="Export To PDF" OnClick="lnkBtnExport_Click"></asp:LinkButton>
                    <a onclick="printPageContent()" href="#">PRINT</a>
                </td>
            </tr>
        </table>
    </div>
    <div id="printArea" style="width: 90%; margin-left: 5%; margin-right: 5%;">
        <table cellpadding="0" cellspacing="0" width="100%" style="border-style: solid solid none solid;
            border-width: 1px; background-color: White; border-color: #808080; margin: 0;
            line-height: 1;">
            <tr>
                <td align="center" style="border-style: none none solid none; border-width: 1px;
                    border-color: #808080; width: 20%">
                    &nbsp;
                </td>
                <td style="width: 50%; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                    align="center">
                    <table width="100%">
                        <tr>
                            <td colspan="2" align="center">
                                <asp:Label ID="lblLabName1" runat="server" Font-Bold="True" Font-Names="Trebuchet MS"
                                    Font-Size="X-Large"></asp:Label>
                            </td>
                        </tr>
                        <tr style="font-family: 'Trebuchet MS'; font-size: small">
                            <td align="center" style="vertical-align: top;">
                                Address :
                                <asp:Label ID="lblAddress" runat="server" Font-Size="10pt"></asp:Label>
                            </td>
                        </tr>
                        <tr style="font-family: 'Trebuchet MS'; font-size: small">
                            <td align="center" style="vertical-align: top;">
                                Phone : &nbsp;<asp:Label ID="lblPhone" runat="server" Font-Size="10pt"></asp:Label>Fax
                                :&nbsp;<asp:Label ID="lblFax" runat="server" Font-Size="10pt"></asp:Label>
                            </td>
                        </tr>
                        <%--    <tr style="font-family: 'Trebuchet MS'; font-size: small">
                            <td align="right" style="width: 20%; vertical-align: top;">
                                Mobile :
                            </td>
                            <td align="left" style="width: 80%;">
                                <asp:Label ID="lblCell" runat="server" Font-Size="10pt"></asp:Label>
                            </td>
                        </tr>
                       <tr style="font-family: 'Trebuchet MS'; font-size: small">
                            <td align="right" style="width: 20%; vertical-align: top;">
                                Email :
                            </td>
                            <td align="left" style="width: 80%;">
                                <asp:Label ID="lblEmail" runat="server" Font-Size="10pt"></asp:Label>
                            </td>
                        </tr>
                        <tr style="font-family: 'Trebuchet MS'; font-size: small">
                            <td align="right" style="width: 20%;">
                                Web :
                            </td>
                            <td align="left" style="width: 80%;">
                                <asp:Label ID="lblWebsite" runat="server" Font-Size="10pt"></asp:Label>
                            </td>
                        </tr>--%>
                    </table>
                </td>
                <td style="width: 20%; border-style: none none solid none; border-width: 1px; border-color: #808080;">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td align="center" colspan="3" style="border-width: 1px; height: 25px; border-color: #808080;
                    width: 100%; font-family: 'Trebuchet MS'; font-size: medium; font-weight: bold;
                    border-bottom-style: solid;">
                    Test Report
                </td>
            </tr>
            <tr>
                <td style="width: 100%" colspan="3">
                    <table cellpadding="0" cellspacing="0" width="100%" style="font-family: 'Trebuchet MS';
                        font-size: small">
                        <tr>
                            <td style="border-width: 1px; height: 25px; border-color: #808080; border-right-style: solid;
                                width: 15%;">
                                <b>&nbsp;Issued To : </b>
                            </td>
                            <td style="width: 55%; height: 25px; border-width: 1px; border-color: #808080; border-right-style: solid;">
                                <b>&nbsp;Authorized Officer FSSAI</b>
                            </td>
                            <td style="width: 15%; height: 25px; border-width: 1px; border-color: #808080; border-right-style: solid;">
                                <b>&nbsp;Lab ID :</b>
                            </td>
                            <td style="width: 15%; height: 25px; padding: 2px;">
                                <asp:Label ID="lblReportNo" runat="server" Font-Size="9pt" Font-Names="Tahoma"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: solid solid none none; border-width: 1px; border-color: #808080">
                                <b>&nbsp;</b>
                            </td>
                            <td style="border-style: solid solid none none; padding: 2px; border-width: 1px;
                                border-color: #808080">
                                <%--<asp:Label ID="LblLabCode" runat="server"></asp:Label>--%>
                                <asp:Label ID="lblOfcAdd" runat="server"></asp:Label>
                            </td>
                            <td style="border-style: solid solid none none; border-width: 1px; border-color: #808080">
                                <b>&nbsp;Report Date :</b>
                            </td>
                            <td style="border-top-style: solid; padding: 2px; border-width: 1px; border-color: #808080">
                                <asp:Label ID="lblReportDate" runat="server" Font-Size="9pt" Font-Names="Tahoma"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center" style="border-style: solid none solid none; height: 25px; border-width: 1px;
                    border-color: #808080; font-family: Trebuchet MS; font-weight: bold;" colspan="3">
                    Sample Particular(s)
                </td>
            </tr>
            <tr>
                <td style="width: 100%;" colspan="3">
                    <table cellpadding="0" cellspacing="0" style="width: 100%; font-family: 'Trebuchet MS';
                        font-size: small;">
                        <tr>
                            <td style="border-style: none solid solid none; height: 25px; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Name of Product
                            </td>
                            <td align="left" style="border-style: none none solid none; height: 25px; border-width: 1px;
                                border-color: #808080;">
                                &nbsp;<asp:Label ID="lblProductName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;">
                                &nbsp;Sample ID
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblSampleID" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <%-- <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Container No
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblContainerNo" runat="server"></asp:Label>
                            </td>
                        </tr>--%>
                        <%-- <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Country of Origin
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblCountryOrigin" runat="server"></asp:Label>
                            </td>
                        </tr>--%>
                        <%-- <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Shelf Life Remaining
                            </td>
                            <td style="width: 50%; border-style: none none solid none; border-width: 1px; border-color: #808080;
                                height: 25px;" align="left">
                                &nbsp;<asp:Label ID="lblShelfLife" runat="server"></asp:Label>
                            </td>
                        </tr>--%>
                        <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Sample Received on
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblSampleRcvd" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Condition of Sample
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblCondSamRcpt" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Analysis Started on
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblAnalysisStrtDt" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Analysis Ended on
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lblAnalysisEndDt" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr style="visibility:hidden;">
                            <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold;" align="left">
                                &nbsp;Analysis Result
                            </td>
                            <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px;
                                border-color: #808080;" align="left">
                                &nbsp;<asp:Label ID="lbl_Result" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center" style="border-style: none none solid none; height: 25px; border-width: 1px;
                    border-color: #808080; font-family: Trebuchet MS; font-weight: bold;" colspan="3">
                    Parameters Tested
                </td>
            </tr>
            <tr>
                <td colspan="4" style="border-style: solid none none none; border-width: 1px; border-color: #838B8B">
                    <asp:GridView ID="GV_LabPARA" runat="server" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" PagerStyle-CssClass="pgr">
                        <Columns>
                            <asp:TemplateField HeaderText="Parameter Tested">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PmTest" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lbl_PmTest1" Text='<%#Eval("ParamTested") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FSS/DGCHS Value">
                                <ItemTemplate>
                                    <asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lblName" Text='<%#Eval("PFAValue") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Method">
                                <ItemTemplate>
                                    <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Result Value">
                                <ItemTemplate>
                                    <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                    <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lblDesignamtion" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="30%" HorizontalAlign="Center" />
                                <ItemStyle Width="30%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <RowStyle Wrap="true" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <%-- <td align="right" style="font-family: Tahoma; vertical-align: middle; font-size: small;
                    font-weight: bold; text-decoration: underline">
                    <br />
                    <br />
                    Remarks :
                </td>--%>
                <td colspan="3" align="left" style="border-width: 1px; border-color: #808080; vertical-align: middle;
                    font-family: Tahoma; font-size: large; font-weight: bold; color: #000000; text-decoration: underline;
                    border-bottom-style:none;">
                    <br />
                    <br />
                    &nbsp;&nbsp;Remarks:&nbsp;
                    <asp:Label runat="server" ID="lbl_Remark" Font-Bold="True" Font-Names="tahoma" Font-Underline="True"
                        Font-Size="Small" ForeColor="Black"></asp:Label>
                    <br />
                    <br />
                    <br />
                    <br /><br /><br /><br />
                </td>
            </tr>
            <tr>
                <td colspan="3" style="border-width: 1px; border-color: #808080; border-bottom-style:solid; ">
                    <table width="100%">
                        <tr>
                            <td style="width:30%;">
                            <span style="font-weight:bold;">Date:</span> <asp:Label ID="lblDate" runat="server" Font-Bold="true"></asp:Label>
                            </td>
                            <td style="width:25%; text-align:center; font-weight:bold;">
                             Laboratory Stamp
                            </td>
                            <td style="width:45%; text-align:right;font-weight:bold;">
                            Name of the Authorised Signatory
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <%-- <tr>
                <td align="left" style="border-style: none none solid none; width:5%; height: 25px; border-width: 1px;
                    border-color: #808080; font-family: Trebuchet MS; font-weight: bold;" colspan="1">
                    Remarks:
                </td>
                <td style="width: 95%; height: 25px; border-style: none none solid none; border-width: 1px;
                    border-color: #808080;" align="left">
                    &nbsp;The given sample does not coform.
                </td>
            </tr>--%>
        </table>
    </div>
    <div align="center" style="width: 100%;">
        <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399;
            background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
            font-weight: bold; color: #CC0066;">
            <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="10pt"></asp:Label>
        </div>
    </div>
    </form>
</body>
</html>
