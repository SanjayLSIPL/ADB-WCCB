<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Scrutiny_BOE_Details.aspx.cs" Inherits="AO_Module_Clarification" MaintainScrollPositionOnPostback="true" EnableViewState="true" %>

<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="CHADetails" TagPrefix="uc" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="uc1" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
   
    <%-- <script src="../JS/Validations.js" type="text/javascript"></script>--%>


<%--    <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
    <link href="../Styles/loading.css" rel="stylesheet" type="text/css" />
    <script src="../JS/Loader.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            
            $('[Id$=btnSubmitApplication]').click(function () {
                debugger;
                var txtxrmk = $('[Id$=txtRemark]').val();
                var status = $('[Id$=drp_ScrStatus]').val();
                if (status == "0") {
                    alert('Enter Scrutiny Status');
                    return false;
                }
            else  if (txtxrmk == "" && status !="1") {
                    alert('Enter Remarks');
                    return false;
                }
            
                
            });
        });
        

        //****************Added BY Jitendra as on 03.03.2016*********************//
        function AlertClr(thisValue) {
            debugger;
            if (thisValue.value == "1") {
                document.getElementById('astr1').style.display = 'none';
            }
            else { document.getElementById('astr1').style.display = 'block'; }

        }
        //********************End************************************************//
    </script>

    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
            text-align: center;
        }

        .ajax__calendar_container {
            position: absolute;
            z-index: 100003 !important;
        }

        .QuickLinksFlyoutPopup {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }

        .list {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .style1 {
            height: 18px;
        }

        .auto-style1 {
            height: 206px;
        }
    </style>


    <script type="text/javascript">
        $(document).ready(function () {
            $('[Id$=lnkUpdateProduct]').click(function () {

                var isValid = false;
                isValid = Page_ClientValidate('GA');

                return isValid;

            });
            var Kacha = $('[Id$=hdnKachaBoE]').val();
            if (Kacha == 'Y') {
                $('[Id$=lblKacha]').html("Kacha BoE Application");
                $('[Id$=lblKacha]').css("font-weight", "Bold");
                $('[Id$=lblKacha]').css("color", "red");
            }
        });
    </script>
    <asp:ScriptManager ID="scrpt" runat="server">
    </asp:ScriptManager>
    <table id="tblMain" runat="server" align="center" border="0" width="940px">
        <tr>
            <td align="left">
                <table align="left" border="0" cellpadding="0" cellspacing="0" style="width: 940px">
                    <tr>
                        <td style="width: 940px" colspan="4">
                            <fieldset runat="server" id="Fieldset1" class="login" style="width: 940px;">
                                <legend>Custom House Agent's Details</legend>
                                <uc:CHADetails ID="CHA" runat="server" />
                            </fieldset>
                        </td>
                    </tr>
                            <tr>
                        <td align="center" colspan="4">
                            <asp:Label ID="lblKacha" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="FD1" class="login" style="width: 940px;">
                                <legend>&nbsp;BOE Detail for PADS Application</legend>
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td colspan="4" align="center" style="font-weight: bold; text-align: center; border-style: solid solid none solid; border-width: 1px; border-color: #C0C0C0" height="30">Consignment ID -
                                            <asp:Label runat="server" ID="lbl_ConID" Text="" Font-Bold="true" Font-Size="10pt"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" height="30" style="border-color: #C0C0C0; font-weight: bold; width: 25%; text-align: left; padding-left: 5px; border-style: solid; border-width: 1px;">Bill of Entry No.&nbsp; &nbsp;<span id="astr"></span>
                                            <%--<asp:Image runat="server" ID="Img_GatewayN" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Enter Gateway IGM Number" />--%>
                                        </td>
                                        <td align="left" style="border-width: 1px; border-style: solid solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            valign="middle">
                                             <asp:Label ID="lblBOE" runat="server"></asp:Label>
                                        </td>
                                        <td align="left" style="border-style: solid solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                            <%--<asp:Image runat="server" ID="Img_PortofEntry" ImageUrl="~/Icons/Q3.png"
                                                ToolTip="Please Select Port of Entry" />--%>Bill of Entry Date&nbsp;
                                        </td>
                                        <td style="border-width: 1px; border-style: solid solid solid none; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;"
                                            align="left" valign="middle">
                                           

                                            <asp:Label ID="lblBOEDt" runat="server"></asp:Label>
                                           

                                        </td>
                                    </tr>
                                    <tr id="trBOEDetail" runat="server">
                                        <td align="left" height="30" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">Gateway IGM Number

                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                           
                                            <asp:Label ID="lblIGM_NO" runat="server"></asp:Label>
                                        </td>
                                        <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">IGM/Arrival Date&nbsp;

                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle;">
                                             <asp:Label ID="lblIGMDt" runat="server"></asp:Label>
                                            
                                        </td>
                                    </tr>
                                        <tr id="tr2" runat="server">
                                        <td align="left" height="30" style="border-style: none solid solid solid; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; font-weight: bold; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">BL/AWB No. &nbsp;

                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; width: 25%; padding-left: 5px; vertical-align: middle; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-left-color: #C0C0C0;">
                                             <asp:Label ID="lblAWB" runat="server" CssClass="textEntry" Width="60%"></asp:Label>
                                        </td>
                                        <td align="left" style="font-weight: bold; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px; width: 25%;">&nbsp;
                                           <asp:HiddenField id="hdnKachaBoE" runat="server"/>
                                        </td>
                                        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; width: 25%; padding-left: 5px; vertical-align: middle;">
                                           
                                            <br />
                                            <br />
                                        </td>
                                    </tr>

                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset7" class="login" style="width: 940px;">
                                <legend>Preferred Date & Time for Sampling</legend>
                                <table width="940px">
                                    <tr>
                                        <td style="margin-left: 5px; font-weight: bold;" align="left" height="30">Preferred Date of Sampling&nbsp;
                                        </td>
                                        <td style="margin-left: 5px;" align="left">

                                            <asp:Label ID="lblPreSamplindDate" runat="server"></asp:Label>
                                        </td>
                                        <td style="width: 25%; margin-left: 5px; font-weight: bold;" align="left">Preferred Time of Sampling&nbsp;
                                        </td>
                                        <td style="width: 25%; margin-left: 5px;" align="left">
                                            <asp:Label ID="lblSamDateTime" runat="server"></asp:Label>

                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset4" class="login" style="width: 940px;">
                                <legend style="margin: 0;">Consignment's Product(s) Details </legend>
                                <PRD:consignmentprd runat="server" ID="prd" />
                            </fieldset>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset2" class="login" style="width: 940px;">
                                <legend style="margin: 0;">Consignment Document Details </legend>
                                <asp:GridView runat="server" ID="grd_Docs" Width="100%" AutoGenerateColumns="False"
                                    CssClass="mGrid2" OnRowDataBound="grd_Docs_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Document Name">
                                            <ItemTemplate>
                                                &nbsp;
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("DOC") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Height="25px" HorizontalAlign="Center" Width="30%" />
                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="30%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Document URL">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hdn_DocName" Value='<%# Bind("URL") %>' />
                                                <asp:HyperLink runat="server" Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma"
                                                    ForeColor="#3B5998" Text="View Document" ID="lnk_DOCURL" Target="_blank"></asp:HyperLink>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Document Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_URL" runat="server" Text='<%# Bind("CD") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                            <ItemStyle HorizontalAlign="Center" Width="25%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Visible To Lab" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_VTL" runat="server" Text='<%# Bind("VL") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>

                                        <asp:BoundField HeaderText="Uploaded On" DataField="DT">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>

                    </tr>







                    <tr>
                        <td colspan="4">
                            <fieldset runat="server" id="Fieldset3" class="login" style="width: 940px;">
                                <legend style="margin: 0;">CHA's Representative For Sampling Details </legend>
                                <REP:charep runat="server" ID="CHAREP" />
                            </fieldset>
                        </td>
                    </tr>


                    <tr>
                        <td colspan="4">&nbsp;
                        </td>
                    </tr>

                    <tr id="trAppApproved" runat="server">
                        <td align="left" colspan="4">
                            <fieldset runat="server" id="Fieldset5" class="login" style="width: 940px;">
                                <legend>Application Approval Status</legend>
                                <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="HSCODE">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHS" runat="server" Text='<%#Bind("HSCODE")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HSCODE")%>' />
                                                <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ITEM")%>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrd" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                                <asp:HiddenField ID="hdnPrd" runat="server" Value='<%#Bind("HSCODE")%>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark" runat="server" Text='<%#Bind("Rem")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>

                    <tr id="trHistory" runat="server">
                        <td align="left" colspan="4" class="auto-style1">
                            <fieldset runat="server" id="Fieldset6" class="login" style="width: 940px;">
                                <legend>Clarification History</legend>
                                <asp:GridView ID="gvNotings" runat="server" AutoGenerateColumns="False" CssClass="mGrid1"
                                    PagerStyle-CssClass="pgr" Width="100%">
                                    <PagerStyle CssClass="pgr" />
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Date of Clarification">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemBy" runat="server" Text='<%#Bind("Date")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Clarification By">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemBy0" runat="server" Text='<%#Bind("RemBy")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <%--  <asp:TemplateField HeaderText="Product">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRem" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Clarification / Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRem0" runat="server" Text='<%#Bind("Clarification")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                    <tr id="Tr1" runat="server">
                        <td align="center">&nbsp;Scrutiny Status&nbsp;<font size="3" color="red">*</font>
                        </td>
                        <td align="left" colspan="3" style="padding: 2px;">
                            <asp:DropDownList Font-Bold="true" runat="server" Width="300px" ID="drp_ScrStatus"  onchange="return AlertClr(this);">
                                <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Accept" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Reject" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Send For Clarification" Value="3"></asp:ListItem>

                            </asp:DropDownList>
                     
                            <br />
                            <div align="left" style="width: 780px">
                                <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 500px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="Label1" runat="server" Text="Enter Scrutiny Status"></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="padding: 5px;"></td>
                    </tr>
                    <tr id="tdRemarks" runat="server">
                        <td align="center" style="width: 45%">Remarks&nbsp;<span id="astr1"><font size="1" color="red">*</font></span>
                        </td>
                        <td align="left" colspan="3" style="padding: 2px;">
                            <asp:TextBox ID="txtRemark" MaxLength="500" Height="50px" Width="500px" TextMode="MultiLine"
                                runat="server"></asp:TextBox>
                       
                            <br />
                            <div align="left" style="width: 780px">
                                <div align="center" runat="server" id="Div_remark" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 500px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="lblRemErr" runat="server" Text=" Enter Remark "></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <div align="center" style="width: 980px">
                                <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399; background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                    <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <div align="center" style="width: 980px">
                                <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600; background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #006400;">
                                    <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                </div>
                            </div>
                            <br />
                            <asp:Button ID="btnSubmitApplication" runat="server" 
                                Text="Submit Application" CssClass="button" Width="120px" OnClick="btnSubmitApplication_Click" />
                            &nbsp;<asp:Button runat="server" ID="Btn_GoBack" Text=" Go Back " class="button"
                                Visible="false" OnClick="Btn_GoBack_Click" Width="70px" />
                               &nbsp;<asp:Button runat="server" ID="btnCancel" Text="Cancel" class="button"
                               OnClick="btnCancel_Click" Width="70px" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <%-- *********Added by jitendra as on 02/05/2014****************--%>
    <div class="loading" align="center" id="modalSending" style="display: none; font-size: medium; font-weight: 500;">
        <img alt="" src="../Images/LoaderImage.gif" width="100px" /><br />
        <br />
        Please wait...
    </div>
</asp:Content>
