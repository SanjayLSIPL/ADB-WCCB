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
        .mGridP {
            width: 100%;
            background-color: #fff;
            margin: 5px 0 10px 0;
            border: solid 1px #000000;
            border-collapse: collapse;
        }

            .mGridP td {
                padding: 2px;
                border: solid 1px #000000;
                color: #000000;
                font-family: Trebuchet MS; /*font-weight: bold;*/
                font-size: smaller;
            }

            .mGridP th {
                padding: 4px 2px;
                color: #000000;
                border-left: solid 1px #000000;
                font-size: 0.9em;
            }

        .auto-style2 {
            height: 25px;
            width: 50%;
        }

        .auto-style4 {
            height: 25px;
            width: 50%;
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
        <div id="dvprint" runat="server" style="width: 90%; margin-left: 5%; margin-right: 5%;">
            <table width="100%">
                <tr>
                    <td align="right">
                        <asp:LinkButton ID="lnkbtnWitoutHeader" runat="server" Text="Report Without Header" OnClick="lnkbtnWitoutHeader_Click"></asp:LinkButton>&nbsp;|| &nbsp;
                    <asp:LinkButton ID="lnkBtnExport" runat="server" Text="Export To PDF" OnClick="lnkBtnExport_Click"></asp:LinkButton>
                        &nbsp;||&nbsp;
                    <a onclick="printPageContent()" href="#">PRINT</a>
                    </td>
                </tr>
            </table>
        </div>
        <div id="printArea" runat="server" style="width: 90%; margin-left: 5%; margin-right: 5%;">
            <table cellpadding="0" cellspacing="0" width="100%" style="border-style: solid solid none solid; border-width: 1px; background-color: White; border-color: #808080; margin: 0; line-height: 1;">
                <tr id="trlabdetail" runat="server">
                    <td id="tdlabdetail" runat="server" style="border-left: 1px none #808080; width:600px; border-right: 1px none #808080; border-top: 1px none #808080; border-bottom: 1px solid #808080;"
                        align="center">
                        <table width="100%" id="tblLabDetail" runat="server">
                            <tr>
                                <td colspan="2" align="center">
                                    <asp:Label ID="lblLabName1" runat="server" Font-Bold="True" Font-Names="Trebuchet MS"
                                        Font-Size="X-Large"></asp:Label>
                                </td>
                            </tr>
                            <tr style="font-family: 'Trebuchet MS'; font-size: small">
                                <td align="center" style="vertical-align: top;">Address :
                                <asp:Label ID="lblAddress" runat="server" Font-Size="10pt"></asp:Label>
                                </td>
                            </tr>
                            <tr style="font-family: 'Trebuchet MS'; font-size: small">
                                <td align="center" style="vertical-align: top;">Phone : &nbsp;<asp:Label ID="lblPhone" runat="server" Font-Size="10pt"></asp:Label>Fax
                                :&nbsp;<asp:Label ID="lblFax" runat="server" Font-Size="10pt"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>

                    <td id="tdlablogo" runat="server" align="center" style="border-style: none none solid none; border-width: 1px; border-color: #808080;">
                        <div id="dvimglogo" runat="server">
                            <img id="imglogo" src="" runat="server" visible="false" />
                        </div>
                    </td>

                </tr>
                <tr>
                    <td colspan="4"></td>
                </tr>
                <tr>

                    <td colspan="1" style="border-left: 1px none #808080; border-right: 1px solid #808080; border-top: 1px none #808080; border-bottom: 1px solid #808080; font-weight: bold;" align="left" class="auto-style4">
                        <b>&nbsp;Test Certificate No : </b><b>&nbsp;<asp:Label ID="lbltestcerno" runat="server"></asp:Label></b>
                    </td>

                    <td colspan="2" style="border-style: none solid solid none; width: 50%; height: 25px; border-width: 1px; border-color: #808080; font-weight: bold;"
                        align="left">
                        <b>&nbsp;Report Date :</b>
                        <asp:Label ID="lblReportDate" runat="server" Font-Size="9pt" Font-Names="Tahoma"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" style="border-style: solid none solid none; height: 25px; border-width: 1px; border-color: #808080; font-family: Trebuchet MS; font-weight: bold;"
                        colspan="3">Lab Analysis Report
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%;" colspan="3">
                        <table cellpadding="0" cellspacing="0" style="width: 100%; font-family: 'Trebuchet MS'; font-size: small;">
                            <tr>
                                <td style="border-style: none solid solid none; height: 25px; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;1. Sample Identification
                                </td>
                                <td align="left" style="border-style: none none solid none; height: 25px; border-width: 1px; border-color: #808080;">&nbsp;<asp:Label ID="lblSampleID" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;">&nbsp;2. Ref No
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblRefNo" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;3. Sample Received From
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblSampleRcvdFrom" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;4. Sample Particulars
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblSampleParticulars" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;5. Volumn / Weight
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblvolandweight" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;6. Sample Recieved Date & Time
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;Time:&nbsp;<asp:Label ID="lblSampleRecdTime" runat="server"></asp:Label>
                                    &nbsp;&nbsp;
                                On:&nbsp;<asp:Label ID="lblSamleRecdOn" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;7. Lot/Batch No
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblLotBatchNo" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;8. Date Of Manufature
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblDateOfManufacture" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;9. Fee Received
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblFeeRevievd" runat="server" Text="Yes"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;10. Lab Code No
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblLabCodeNo" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3"></td>
                            </tr>

                            <tr>
                                <td colspan="2" style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold; font-size: large;"
                                    align="left">&nbsp;A. Physical Examination
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3"></td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;11. Type Of Packaging
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblTypeOfPackaging" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;12. Condition Of Package
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblConditionOfPackage" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;13. Phsycal Appearance Of Sample
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblPhsyAppofSample" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;14. Labelling - Details Sufficient
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblLablingDetaSuffint" runat="server"></asp:Label>
                                </td>
                            </tr>


                            <tr>
                                <td colspan="3"></td>
                            </tr>

                            <tr>
                                <td colspan="2" style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold; font-size: large;"
                                    align="left">&nbsp;B. Laboratory Analysis
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3"></td>
                            </tr>
                            <tr>
                                <td style="width: 100%" colspan="4">
                                    <table cellpadding="0" cellspacing="0" width="100%" style="font-family: 'Trebuchet MS'; font-size: small border-style: none solid solid none; border-width: 1px; border-color: #808080;">


                                        <tr>
                                            <td style="border-left: 1px none #808080; border-right: 1px solid #808080; border-top: 1px none #808080; border-bottom: 1px solid #808080; font-weight: bold;" align="left" class="auto-style2">
                                                &nbsp;15. Analysis Start Date
                                            </td>

                                            <td colspan="1" style="border-style: none solid solid none; width: 50%; height: 25px; border-width: 1px; border-color: #808080;"
                                                align="left">&nbsp;<asp:Label ID="lblAnalysisStartDate" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="1" style="border-style: none solid solid none; width: 50%; height: 25px; border-width: 1px; border-color: #808080;"
                                                align="left">
                                                &nbsp;16. Analysis Completion Date
                                            </td>
                                            <td colspan="1" style="border-style: none solid solid none; width: 50%; height: 25px; border-width: 1px; border-color: #808080;"
                                                align="left">&nbsp;<asp:Label ID="lblAnalysisCompDate" runat="server" Font-Size="9pt" Font-Names="Tahoma"></asp:Label>
                                            </td>
                                        </tr>
                                        </table>
                                </td>
                            </tr>


                            <tr style="visibility: hidden;">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;Analysis Result
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lbl_Result" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>


                <tr>
                    <td align="center" style="border-style: none none solid none; height: 25px; border-width: 1px; border-color: #808080; font-family: Trebuchet MS; font-weight: bold;"
                        colspan="3">Test Result
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="border-style: solid none none none; border-width: 1px; border-color: #838B8B">
                        <asp:GridView ID="GV_LabPARA" runat="server" Width="100%" AutoGenerateColumns="False"
                            CssClass="mGrid1" PagerStyle-CssClass="pgr">
                            <Columns>
                                <asp:TemplateField HeaderText="S No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSno" Text='<%#Eval("SNo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                    <ItemStyle Width="5%" HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Quality Characteristics">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_PmTest" runat="server" Visible="false">0</asp:Label>
                                        <asp:Label ID="lblqualitycha" runat="server" Text='<%#Eval("QualityCharacteristics") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Specified Value">
                                    <ItemTemplate>
                                        <asp:Label ID="lblspecidyval" runat="server" Text='<%#Eval("SpecifiedValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Name of the Method">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText=" Test Results (Value)">
                                    <ItemTemplate>
                                        <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                        <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <RowStyle Wrap="true" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>

                    <td colspan="3" align="left" style="border-width: 1px; border-color: #808080; vertical-align: middle; font-family: Tahoma; font-size: large; font-weight: bold; color: #000000; border-bottom-style: none;">
                        <br />
                        <br />
                        &nbsp;C. Conclusions:&nbsp;
                    <br />
                        <br />
                        &nbsp;<asp:Label runat="server" ID="lbl_Remark" Font-Bold="True" Font-Names="tahoma" Font-Underline="false"
                            Font-Size="Small" ForeColor="Black"></asp:Label>
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="3" >
                        <table width="100%">
                            <tr>
                                <td style="width: 30%;">
                                    <span style="font-weight: bold;">Place:</span>
                                </td>
                                <td style="width: 25%; text-align: center; font-weight: bold;">
                                </td>
                                <td style="width: 45%; text-align: right; font-weight: bold;">
                                    Signature
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        &nbsp;
                    </td>
                </tr>
                                <tr>
                    <td colspan="3">
                        &nbsp;
                    </td>
                </tr>
                 <tr>
                    <td colspan="3" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;">
                        <table width="100%">
                            <tr>
                                <td style="width: 30%;">
                                    <span style="font-weight: bold;">Date:</span>
                                    <asp:Label ID="lblDate" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                                <td style="width: 25%; text-align: center; font-weight: bold;">
                                </td>
                                <td style="width: 45%; text-align: right; font-weight: bold;">
                                    Name and Seal and Designation
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <div align="center" style="width: 100%;">
            <div align="center" runat="server" id="ER_DIV" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="10pt"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
