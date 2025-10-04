<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LabTestedReportBformat.aspx.cs"
    Inherits="Labs_LabTestedReportBformat" %>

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

        .auto-style4 {
            height: 25px;
            width: 50%;
        }
        .htxt{
		font-family:Arial, Helvetica, sans-serif;
		font-size:14px;
		color:#303030;
		font-weight:bold;
		}
		.htxtnor{
		font-family:Arial, Helvetica, sans-serif;
		font-size:12px;
		color:#303030;
		}
		.nortify{
		font-family:Arial, Helvetica, sans-serif;
		font-size:13px;
		color:#9D0000;
		font-weight:bold;
		}
		.mainhd{
		font:Arial, Helvetica, sans-serif;
		font-size:14px;
	    color:#ffffff;
		font-weight:bold;
		line-height:25px;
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
                        <asp:LinkButton ID="lnkbtnWitoutHeader" runat="server" Text="Report Without Header" OnClick="lnkbtnWitoutHeader_Click" Visible="false"></asp:LinkButton>&nbsp;&nbsp;
                    <asp:LinkButton ID="lnkBtnExport" runat="server" Text="Export To PDF" OnClick="lnkBtnExport_Click"></asp:LinkButton>
                        &nbsp;||&nbsp;
                    <a onclick="printPageContent()" href="#">PRINT</a>
                    </td>
                </tr>
            </table>
        </div>
        <div id="printArea" runat="server" style="width: 90%; margin-left: 5%; margin-right: 5%; font-family:Arial; font-size:smaller;">

            <table cellpadding="5" cellspacing="3" width="100%" style="border-style: solid solid solid solid; border-width: 1px; background-color: White; border-color: #808080; margin: 0; line-height: 1; padding:5px; font-size:small;">
                <tr id="trlabdetail" runat="server">
                    <td id="tdlabdetail" runat="server" style="border-left: 0px none #808080; width:600px; border-right: 0px none #808080; border-top: 0px none #808080; border-bottom: 0px solid #808080;"
                        align="center">
                        <table width="100%" id="tblLabDetail" runat="server">
                            <tr>
                                <td colspan="2" align="center">
                                  
                                </td>
                            </tr>
                            <tr style="font-family: 'Trebuchet MS'; font-size: small">
                                <td align="center" style="vertical-align: top;">
                              
                                </td>
                            </tr>
                            <tr style="font-family: 'Trebuchet MS'; font-size: small">
                                <td align="center" style="vertical-align: top;">
                                </td>
                            </tr>
                        </table>
                    </td>

                    <td id="tdlablogo" runat="server" align="center" style="border-style: none none solid none; border-width: 0px; border-color: #808080;">
                        <div id="dvimglogo" runat="server">
                          
                        </div>
                    </td>

                </tr>
                <tr>
                    <td colspan="4"><asp:Label ID="lblLabName1" runat="server" Visible="false"></asp:Label> <asp:Label ID="lblAddress" runat="server" Font-Size="10pt" Visible="false"></asp:Label>
                            <asp:Label ID="lblPhone" runat="server" Font-Size="10pt" Visible="false"></asp:Label>
                                &nbsp;<asp:Label ID="lblFax" runat="server" Font-Size="10pt" Visible="false"></asp:Label><br /><br /><br /></td>
                </tr>
                <tr><td colspan="4" style="text-align:center;"><span class="htxt">FORM B </span><br /><br /> Report of Food Analyst/Authorised Signatory of recognized laboratory<br /><br />
                      <b>&nbsp;Report No : </b><b>&nbsp;<asp:Label ID="lbltestcerno" runat="server"></asp:Label> </b>
                    </td></tr>
                <tr>

                    <td colspan="4" style="border-left: 1px none #808080; border-top: 1px none #808080; border-bottom: 1px solid #808080; font-weight: bold;" align="left" class="auto-style4">
                      <table width="100%" id="tblDatePage" runat="server"><tr><td style="font-size:11px;" >
                        <%--  <b>&nbsp;Report No : </b><b>&nbsp;<asp:Label ID="lbltestcerno" runat="server"></asp:Label> </b>--%>
                            </td><td style="font-size:11px;" align="left" width="380px"><b>&nbsp;Report Date :<asp:Label ID="lblReportDate" runat="server" Font-Size="9pt" Font-Names="Tahoma"></asp:Label></b> 
                        </td><td style="font-size:11px;" align="right">
                            <b>&nbsp;Page 1 of 2</b> 
                              </td></tr></table>
                    </td>
                </tr>
             
                        
              <tr><td colspan="2" style="font-size:13px; line-height:16px;"><span class="htxt">To,<br />
                  </span><br />
                   <div style="padding-left:5px; line-height:20px;">   
                  <asp:Label ID="lbl_AOname" runat="server"></asp:Label>
                    <asp:Label ID="lbl_AddressAO" runat="server" wrap="true" style="word-wrap:normal;word-break:break-all"><br /></asp:Label>
                       </div>
                    </td><td colspan="2">&nbsp;</td>
                  
              </tr>

                <tr>
                  <td colspan="4" valign="top" style="text-align:justify; font-size:13px; line-height:16px; line-height:20px;"><p class="htxtnor">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; I <span class="htxt" style="text-decoration:underline;"><asp:Label ID="lbl_Labassistance" runat="server"></asp:Label></span>&nbsp;(<asp:Label ID="lbl_analysistdesignation1" runat="server"></asp:Label>) duly appointed under the provisional of food safety and standards Act, 2006, (34 of 2006), for
                       <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_labname" runat="server"></asp:Label></span>&nbsp; (<span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lblLabCodeNo" runat="server"></asp:Label></span>)&nbsp;Certified that , (name of the local area/name of the port)  received from <span class="htxt" style="text-decoration:underline;"><asp:Label ID="lbl_receivedfrom" runat="server"></asp:Label></span>
                       a sample of <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_itemDescription" runat="server"></asp:Label></span>, bearing Code Number and Serial Number <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_SerialNumber" runat="server"></asp:Label></span>
                    of Designated Officer/Authorised Officer of <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_port" runat="server"></asp:Label></span> area on <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_fromdate" runat="server"></asp:Label></span> (date of receipt of sample) for analysis.<br />
                    <br />
                    
                    The condition of seals on the container and the outer covering of receipt was as follows:<br />
                    
                    Sample was enclosed in <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_packing" runat="server"></asp:Label></span>.<br />
                    <br />
                    
                    I found that the sample to be  <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_Itemdescription2" runat="server"></asp:Label></span> (category of the sample)  falling under Regulation No.<span class="htxt" style="text-decoration:underline;"> <asp:Label ID="lbl_regulationno" runat="server"></asp:Label> </span>
                       of food safety and standards (food products & food additives) Regulations, 2011.
                    
                    </p>
                    The sample <span class="htxt"  style="text-decoration:underline;"><asp:Label ID="lbl_Itemdescription3" runat="server"></asp:Label></span>
                    <span id="parahide" runat="server" style="margin:0 0 0 0;">  &nbsp;was in a condition fit for analysis and has been analysed on <span class="htxt" style="text-decoration:underline;"><asp:Label ID="lbl_dates" runat="server"></asp:Label></span> 
                     and the results of its analysis is  given below :</span>
                   <asp:Label ID="lbl_notFit" Text="was not in condition fit for analysis for given below :" runat="server"></asp:Label>
                   <p id="paraReason" runat="server"> <span class="nortify">Reasons:</span>&nbsp;<span class="htxt"  style="text-decoration:underline;"></span></p>                  
                      <br />
                    </td>
                </tr>
                 <%-- 
                <tr><td colspan="4" style="text-align:justify; font-size:13px; line-height:16px;"> <br /><br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Certified that I <asp:Label ID="lbl_Labassistance" runat="server"></asp:Label> (name of the Food Analyst/Authorised Signatory of recognized laboratory) duly appointed under the provisional of food safety and standards Act, 2006
                    ,<br />(34 of 2006), for <asp:Label ID="lbl_labname" runat="server"></asp:Label> (name of the local area/name of the port)  received from <asp:Label ID="lbl_receivedfrom" runat="server"></asp:Label> a sample of<br />
                    <asp:Label ID="lbl_itemDescription" runat="server"></asp:Label> ,bearing Code Number and Serial Number.<asp:Label ID="lbl_SerialNumber" runat="server"></asp:Label>
                    of Designated Officer/Authorised Officer of <asp:Label ID="lbl_port" runat="server"></asp:Label><br /> area on <asp:Label ID="lbl_fromdate" runat="server"></asp:Label>(date of receipt of sample) for analysis.<br /><br />
                    
                    The condition of seals on the container and the outer covering of receipt was as follows:<br /><br />
                    Sample was enclosed in <asp:Label ID="lbl_packing" runat="server"></asp:Label>.<br /><br />
                    
                    I found that the sample to be  <asp:Label ID="lbl_Itemdescription2" runat="server"></asp:Label>(category of the sample)  falling under Regulation No. <asp:Label ID="lbl_regulationno" runat="server"></asp:Label> 
                    <br />of food safety and standards (food products & food additives) Regulations, 2011.
                    
                    The sample <asp:Label ID="lbl_Itemdescription3" runat="server"></asp:Label>
                    <p id="parahide" runat="server" style="margin:0 0 0 0;">
                    was in a condition fit for analysis and has been analysed on <asp:Label ID="lbl_dates" runat="server"></asp:Label> 
                    (give date of starting and completion of analysis) and the results of<br /> its analysis is  given below :</p>
                    <asp:Label ID="lbl_notFit" Text="was not in condition fit for analysis for given below :" runat="server"></asp:Label><br /><br />
                    Reasons :-----------------------------------------------------------------------------------------------------------------------------
                    </td></tr>--%>
                <tr>
                    <td align="left" style="border-style: solid none solid none; height: 25px; border-width: 1px; border-color: #808080; font-family: Trebuchet MS; font-weight: bold;"
                        colspan="3">&nbsp;Analysis Report
                    </td>
                </tr>
           

                
                <tr>
                    <td style="width: 100%;" colspan="3">
                       <%-- <div style="min-height:250px;">--%>

                        
                        <table cellpadding="0" cellspacing="0" style="width: 100%; font-family: 'Trebuchet MS'; font-size:13px; font-family:Arial;">
                            <tr>
                                <td style="border-style: none solid solid none; height: 25px; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;1. Sample Description
                                </td>
                                <td align="left" style="border-style: none none solid none; height: 25px; border-width: 1px; border-color: #808080;">&nbsp;<asp:Label ID="lbl_Itemdescription4" runat="server"></asp:Label>
                                </td>
                            </tr>
                               <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;2. Physical Appearance
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblPhsyAppofSample" runat="server"></asp:Label>
                                </td>
                            </tr>
                                         <tr>
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;3. Labeling Requirements
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblLabel" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trIngredient" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;i) List of Ingredient
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblListofInGrad" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr id="trNutriInfo" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;ii) Nutritional Information
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblNutritionInfo" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr id="trVegorNonVeg" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;iii) Declaration Regarding Veg or Non Veg
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblVegOrNonVeg" runat="server"></asp:Label>
                                </td>
                            </tr>
                            
                            <tr id="trFoodAdd" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;iv) Declaration regarding food additives
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblFoodAdditive" runat="server"></asp:Label>
                                </td>
                            </tr>
                               <tr id="trVolWt" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;v). Volume / Weight
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblvolandweight" runat="server"></asp:Label>
                                    <asp:Label ID="lblUnit" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr id="trBatchNo" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;vi) Lot/Code/Batch No 
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblLotBatchNo" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr id="trPacking" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;vii) Date of manufacturing /Packing
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblDateOfManufacture" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trBestBefore" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;viii) Best before and Use by date
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblBestBeforeDate" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trCorigin" runat="server">
                                <td style="width: 50%; height: 25px; border-style: none solid solid none; border-width: 1px; border-color: #808080; font-weight: bold;"
                                    align="left">&nbsp;ix) Country of Origin
                                </td>
                                <td style="width: 50%; height: 25px; border-style: none none solid none; border-width: 1px; border-color: #808080;"
                                    align="left">&nbsp;<asp:Label ID="lblCountryofOrigin" runat="server"></asp:Label>
                                </td>
                            </tr>
                     
                   
                     <asp:Label ID="lblFeeRevievd" runat="server" Text="Yes" Visible="false"></asp:Label>
                       
                   
                     <asp:Label ID="lblTypeOfPackaging" runat="server" Visible="false"></asp:Label>
                     <asp:Label ID="lblConditionOfPackage" runat="server" Visible="false"></asp:Label>
<asp:Label ID="lblLablingDetaSuffint" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="lblAnalysisStartDate" runat="server"  Visible="false"></asp:Label>           
<asp:Label ID="lblAnalysisCompDate" runat="server" Font-Size="9pt" Font-Names="Tahoma"  Visible="false"></asp:Label>
                            
<asp:Label ID="lbl_Result" runat="server" Visible="false"></asp:Label>
 <asp:Label ID="lbl_labname4" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblSamleRecdOn" runat="server" Visible="false"></asp:Label>
                     
                        </table>
                         <%--   </div>--%>
                    </td>
                </tr>
       
                <tr>
                    <td align="center" style="border-style: none none solid none; height: 25px; border-width: 0px; border-color: #808080; font-family: Trebuchet MS; font-weight: bold;"
                        colspan="3">
                    </td>
                </tr>
                 <tr id="formhead" runat="server">
                     <td colspan="4" style="text-align:center;font-size:13px;">FORM B <br /><br /> Report Of Food Analyst/Authorised Signatory of recognized laboratory<br /><br />  <b>&nbsp;Report No : </b><b>&nbsp;<asp:Label ID="lbltestcerno1" runat="server"></asp:Label> </b>
                     </td></tr>
                <tr id="tblDatePage1" runat="server">

                    <td colspan="4" style="border-left: 1px none #808080; border-right: 1px solid #808080; border-top: 1px solid #808080; border-bottom: 1px solid #808080; font-weight: bold;" align="left" class="auto-style4">
                      <table  width="100%"><tr><td style="font-size:11px;">
                        <%--  <b>&nbsp;Report No : </b><b>&nbsp;<asp:Label ID="lbltestcerno1" runat="server"></asp:Label> </b>--%>
                            </td><td style="font-size:11px;" width="360px"><b>&nbsp;Report Date :<asp:Label ID="lblReportDate1" runat="server" Font-Size="9pt" Font-Names="Tahoma"></asp:Label></b> 
                        </td><td style="font-size:11px;" align="right">
                            <b>&nbsp;Page 2 of 2</b> 
                              </td></tr></table>
                    </td>
                </tr>
                <%--<tr><td colspan="4">&nbsp;&nbsp;&nbsp;</td></tr>--%>
                <tr>
                    <td colspan="4" style="border-style: solid none none none; border-width: 0px; border-color: #838B8B;font-size:13px;">
                        <asp:GridView ID="GV_LabPARA" runat="server" Width="100%" AutoGenerateColumns="False"
                            CssClass="mGrid1" PagerStyle-CssClass="pgr" OnRowDataBound="GV_LabPARA_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="S No." HeaderStyle-Font-Size="11px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSno" Text='<%#Eval("SNo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                    <ItemStyle Width="5%" HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Quality Characteristics" HeaderStyle-Font-Size="11px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_PmTest" runat="server" Visible="false">0</asp:Label>
                                        <asp:Label ID="lblqualitycha" runat="server" Text='<%#Eval("QualityCharacteristics") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Name of the Method of the test used" HeaderStyle-Font-Size="11px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText=" Results" HeaderStyle-Font-Size="11px">
                                    <ItemTemplate>
                                        <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                        <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                    <ItemStyle Width="20%" HorizontalAlign="Center" />
                                </asp:TemplateField>
                       <asp:TemplateField HeaderText="Prescribed Standards as per <br /> (a) Food Safety and Standards (Food Products and Food additive ) Regulations,2011<br />(b) As per label declaration for proprietary food <br />(c) As per provisions of the Act , rules and regulations for both the above" HeaderStyle-Font-Size="11px">                                 
                                <ItemTemplate>
                                        <asp:Label ID="lblspecidyval" runat="server" Text='<%#Eval("SpecifiedValue") %>'></asp:Label>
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
                    <td  colspan="4" style="font-size:13px; line-height:16px;">
                 <b>Opinion :</b> <asp:Label ID="lblFailRmks" runat="server"></asp:Label><br />
                        <asp:Label ID="lbl_SerialNumber2" runat="server" Visible="false"></asp:Label> &nbsp;&nbsp;<b><asp:Label ID="lbl_conforms" runat="server" Visible="false"></asp:Label></b> 
                       <%-- to the COA with respect to tested parameter & values--%>
                 <asp:Label ID="lbl_unremarks" runat="server" Visible="false"></asp:Label>
             <br /><br />
                        <p style="text-align:right;">
                      <asp:Label ID="lbl_foodanalysist" runat="server" Visible="false"></asp:Label> <br />
                    <asp:Label ID="lbl_analysistdesignation" runat="server" Visible="false"></asp:Label>     <br />
                    Signed this&nbsp;<b><asp:label ID="lblDay" runat="server"></asp:label></b>&nbsp;day of&nbsp;<b><asp:label ID="lblDate" runat="server"></asp:label></b><br /><br /><br />     
               <asp:Label ID="lbl_labname1" runat="server"></asp:Label><br />
                    (Sd/-) Food Analyst/Authorised Signatory of recognized laboratory.<br /><br /><br /><br /><br />
          </p>
              
                     
          <%--        <br />  1. Test Result related only to the sample (s) tested.
                   <br /> 2.Test certificate in full or part shall not be reproduced unless written permission is obtained from --%> 
              <asp:Label ID="lbl_labname3" runat="server" Visible="false"></asp:Label>
                        <br />
                        <br />
                        <br />
                        <br />
                        <br />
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
