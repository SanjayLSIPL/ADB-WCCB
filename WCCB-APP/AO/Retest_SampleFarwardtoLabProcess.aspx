<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Retest_SampleFarwardtoLabProcess.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="AO_Retest_SampleFarwardtoLabProcess" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDocLab.ascx" TagName="ConsignmentDocs"
    TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/VisualInspectionHistory.ascx" TagName="VIH" TagPrefix="HISTORY" %>
<%@ Register Src="~/UserControl/VisualInspectionDetails.ascx" TagName="VI" TagPrefix="Visual" %>
<%@ Register Src="~/UserControl/AnalysisDetails.ascx" TagName="Analysis" TagPrefix="ANA" %>
<%@ Register Src="~/UserControl/ScrutinyByAo.ascx" TagName="Scrutiny" TagPrefix="SCR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr1">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent's Details</legend>
                    <cha:chadetails runat="server" ID="CHA" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Basic Consignment Details</legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Product(s) Details </legend>
                    <PRD:ConsignmentPRD runat="server" ID="prd" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Document Details </legend>
                    <CDocs:ConsignmentDocs runat="server" ID="Cdocs" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset5" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA's Representative For Sampling Details </legend>
                    <REP:CHAREP runat="server" ID="CHAREP" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset10" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Scrutiny By Authorized Officer Details</legend>
                    <SCR:Scrutiny runat="server" ID="Scrutiny" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset6" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Clarification History</legend>
                    <CLAR:Clarification runat="server" ID="ghg" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset8" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Visual Inspection History</legend>
                    <HISTORY:VIH runat="server" ID="history" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Visual Inspection Details</legend>
                    <Visual:VI runat="server" ID="visual" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset9" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Previous Laboratory Analysis Details</legend>
                    <ANA:Analysis runat="server" ID="Analysis" />
                </fieldset>
            </td>
        </tr>
        <tr runat="server" id="Row_Process">
            <td>
                <fieldset runat="server" id="Fieldset11" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Laboratory Selection</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td class="bold" style="border: 1px solid #C0C0C0; height: 25px; width: 15%;">
                                &nbsp; &nbsp; Mode Of Dispatch &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="img" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Mode of dispatching the samples from the FSSAI office/CFS to the laboratory. Select a transportation mode from the dropdown. This field is mandatory." />--%>
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: top; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 40%;">
                                <asp:DropDownList runat="server" ID="drp_DispatchMode">
                                    <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                    <%-- <asp:ListItem Text="By Hand" Value="1"></asp:ListItem>--%>
                                    <asp:ListItem Text="By Post" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="By Courrier" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="FSSAI Representative" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Lab Representative" Value="5"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="RequiredFieldValidator1"
                                    ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Select Dispatch Mode &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                    CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="drp_DispatchMode"></asp:RequiredFieldValidator>
                            </td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 15%;">
                                &nbsp; &nbsp; Date Of Dispatch&nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Date of dispatching the samples from the FSSAI office/CFS to the laboratory. Select a date from the calander. This field is mandatory." />--%>
                            </td>
                            <td style="width: 30%; border-style: solid solid solid none; vertical-align: top;
                                height: 25px; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox runat="server" onkeypress="return false;" Width="140px" Height="20px"
                                    ID="txt_DispatchDT"></asp:TextBox>&nbsp;<asp:Image runat="server" ID="img_Cal" ToolTip="Click Here For Calender"
                                        ImageUrl="~/Images/cal1.jpg" />
                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                    runat="server" TargetControlID="txt_DispatchDT" WatermarkText="DD/MM/YYYY">
                                </cc1:TextBoxWatermarkExtender>
                                <cc1:CalendarExtender runat="server" ID="cal" OnClientDateSelectionChanged="checkDategreater"
                                    Format="dd/MM/yyyy" TargetControlID="txt_DispatchDT" PopupButtonID="img_Cal">
                                </cc1:CalendarExtender>
                                <br />
                                <asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="rqd_Date" ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Date Required &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                    CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="txt_DispatchDT"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 15%; height: 30px;">
                                &nbsp; &nbsp; Laboratory Name &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Laboratory name to which the sample(s) are to be sent for analysis. Select a laboratory name from the drop down list.This field is mandatory." />--%>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                vertical-align: top; height: 30px; width: 40%;">
                                <asp:DropDownList runat="server" ID="drp_Labs">
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="RequiredFieldValidator2"
                                    ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Select Laboratory &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                    CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="drp_Labs"></asp:RequiredFieldValidator>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 15%;">
                                &nbsp; &nbsp; Remarks<%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Remarks/Comments you may want to give to the laboratory about sample(s).This field is NOT mandatory." />--%>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 30%;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" CssClass="textEntry1" TextMode="MultiLine"
                                    Height="40px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="width: 15%; border-style: none solid solid solid; height: 40px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Tests To Perform &nbsp;<font size="1" color="red">*</font>
                                <%--<asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Select Test(s) to perform on the sample(s), For multiple selection press and hold CTRL key and select the test names fromt the list.This field is mandatory." />--%>
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; height: 40px;
                                border-color: #C0C0C0;">
                                <asp:ListBox runat="server" SelectionMode="Multiple" ID="lst_Tests" Height="100px">
                                </asp:ListBox>
                                <br />
                                <asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="RequiredFieldValidator3"
                                    ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Select Tests &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                    CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="lst_Tests"></asp:RequiredFieldValidator>
                            </td>
                            <td class="bold" style="width: 15%; border-style: none solid solid solid; height: 40px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;Any Other Special
                                <br />
                                &nbsp;Tests To Perform<%--<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Enter the name(s) of any additional tests that you may want laboratory to perform on the selected samples.This field is NOT mandatory." />--%>
                            </td>
                            <td class="bold" style="width: 15%; vertical-align: top; border-style: none solid solid solid;
                                height: 40px; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txt_SpecialTests" Height="90px" CssClass="textEntry1"
                                    TextMode="MultiLine" Width="99%"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" Enabled="True"
                                    TargetControlID="txt_SpecialTests" WatermarkCssClass="watermarked" WatermarkText="Please Enter Names of Any Other Special Tests To Be Performed...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Submit" ValidationGroup="gp1" Width="140px" CssClass="button"
                                    Text="FORWARD SAMPLES" OnClick="btn_Submit_Click" />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" Text="CANCEL"
                                    OnClick="btn_Cancel_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
