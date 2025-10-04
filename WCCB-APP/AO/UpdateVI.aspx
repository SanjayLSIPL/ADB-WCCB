<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" MaintainScrollPositionOnPostback="true"
    AutoEventWireup="true" CodeFile="UpdateVI.aspx.cs" Inherits="AO_UpdateVI" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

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
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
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
                    <legend style="margin: 0;">Visual Inspection Update Options</legend>
                    <asp:ScriptManager runat="server" ID="scrpl">
                    </asp:ScriptManager>
                    <asp:UpdatePanel runat="server" ID="pnlup" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="border: 1px solid #C0C0C0; width: 25%;" class="bold">
                                        &nbsp;&nbsp;Samples Collected&nbsp; <font size="1" color="red">*</font>
                                        <%--<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png"
                                            AlternateText="image" ToolTip="Select YES if the samples were collected or give reasons remarks for not collecting samples" />--%>
                                    </td>
                                    <td align="left" style="border-style: solid solid solid none; vertical-align: middle;
                                        border-width: 1px; border-color: #C0C0C0; width: 25%;">
                                        &nbsp;
                                        <asp:RadioButtonList AutoPostBack="true" Width="150px" Font-Bold="true" RepeatDirection="Horizontal"
                                            runat="server" ID="rbtn_SamplDone" BorderColor="#CCCCCC" BorderStyle="Solid"
                                            BorderWidth="1px" OnSelectedIndexChanged="rbtn_SamplDone_SelectedIndexChanged">
                                            <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                            <asp:ListItem Selected="True" Text="YES" Value="1"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        width: 25%;" class="bold">
                                        &nbsp;&nbsp;Remarks&nbsp;<%--<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png"
                                            AlternateText="image" ToolTip="Enter reasons/remarks if the samples were not collected." />--%>
                                    </td>
                                    <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        width: 25%;">
                                        <asp:TextBox CssClass="textEntry" MaxLength="500" Width="80%" Enabled="false" runat="server"
                                            ID="txt_Remarks" TextMode="MultiLine"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender ID="txt" runat="server" WatermarkCssClass="watermarked"
                                            WatermarkText="Please Enter Remarks..." TargetControlID="txt_Remarks">
                                        </cc1:TextBoxWatermarkExtender>
                                    </td>
                                </tr>
                                <tr runat="server" id="row">
                                    <td colspan="4">
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                    border-color: #C0C0C0; width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Special Conditions&nbsp;<font size="1" color="red">*</font>
                                                    <%--<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                                                        AlternateText="image" ToolTip="Please select special considitions from the drop down, If Any. This selection is mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                        Font-Size="X-Small" ForeColor="Black" ID="drpdwn_SpclConditions">
                                                        <asp:ListItem Selected="True" Text="None" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Frozen" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Specific Temprature" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Remarks For Special Consitions&nbsp;<%--<asp:Image runat="server" ID="Image4"
                                                        ImageUrl="~/Icons/Q3.png" AlternateText="image" ToolTip="Please enter remarks about the special conditions of the consignment/samples.This field is NOT mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:TextBox CssClass="textEntry" MaxLength="500" runat="server" ID="txt_RemarksSpclCond"
                                                        Width="80%" TextMode="MultiLine"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" WatermarkCssClass="watermarked"
                                                        WatermarkText="Please Enter Remarks..." TargetControlID="txt_RemarksSpclCond">
                                                    </cc1:TextBoxWatermarkExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                    border-color: #C0C0C0; width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Damages&nbsp;<font size="1" color="red">*</font>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                        Font-Size="X-Small" ForeColor="Black" ID="drpdwn_Damages">
                                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                                        <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Remarks For Damages&nbsp;<%--<asp:Image runat="server" ID="Image6" ImageUrl="~/Icons/Q3.png"
                                                        AlternateText="image" ToolTip="Please enter remarks about the damages of the container or the items inside the container.This field is NOT mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:TextBox CssClass="textEntry" MaxLength="500" runat="server" ID="txt_RemarksDamages"
                                                        Width="80%" TextMode="MultiLine"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" WatermarkText="Please Enter Remarks..."
                                                        WatermarkCssClass="watermarked" TargetControlID="txt_RemarksDamages">
                                                    </cc1:TextBoxWatermarkExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                    border-color: #C0C0C0; width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Labelling&nbsp;<font size="1" color="red">*</font><%--<asp:Image runat="server" ID="Image7" ImageUrl="~/Icons/Q3.png"
                                                        AlternateText="image" ToolTip="Please select appropriate value from the drop down for labelling, This selection is mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                        Font-Size="X-Small" ForeColor="Black" ID="drpdwn_Labeling">
                                                        <asp:ListItem Value="1">Not Applicable</asp:ListItem>
                                                        <asp:ListItem Value="2">Not Complied</asp:ListItem>
                                                        <asp:ListItem Value="3" Selected="True">Complied</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Remarks For Labelling&nbsp;<%--<asp:Image runat="server" ID="Image8" ImageUrl="~/Icons/Q3.png"
                                                        AlternateText="image" ToolTip="Please enter remarks about the labelling.This field is NOT mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:TextBox CssClass="textEntry" MaxLength="500" runat="server" ID="txt_RemarksLabeling"
                                                        Width="80%" TextMode="MultiLine"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" WatermarkText="Please Enter Remarks..."
                                                        WatermarkCssClass="watermarked" TargetControlID="txt_RemarksLabeling">
                                                    </cc1:TextBoxWatermarkExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                    border-color: #C0C0C0; width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Physical Conditions&nbsp;<font size="1" color="red">*</font><%--<asp:Image runat="server" ID="Image9" ImageUrl="~/Icons/Q3.png"
                                                        AlternateText="image" ToolTip="Please select a status for the physical conditions of the Consignment/Container. This selection is mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                        Font-Size="X-Small" ForeColor="Black" ID="drpdwn_PhysicalItems">
                                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                        <asp:ListItem Selected="True" Value="1">Satisfactory</asp:ListItem>
                                                        <asp:ListItem Value="2">Not Satisfactory</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Remarks For Physical Conditions&nbsp;<%--<asp:Image runat="server" ID="Image10"
                                                        ImageUrl="~/Icons/Q3.png" AlternateText="image" ToolTip="Please enter remarks about the Physical conditions.This field is NOT mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:TextBox CssClass="textEntry" MaxLength="500" runat="server" ID="txt_RemarksPhy"
                                                        Width="80%" TextMode="MultiLine"></asp:TextBox>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" WatermarkText="Please Enter Remarks..."
                                                        WatermarkCssClass="watermarked" TargetControlID="txt_RemarksPhy">
                                                    </cc1:TextBoxWatermarkExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                                    border-color: #C0C0C0; width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Packing Type &nbsp;<font size="1" color="red">*</font>
                                                    <%--<asp:Image runat="server" ID="Image11" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                        ToolTip="Please select packing type from the list, This selection is mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                        Font-Size="X-Small" ForeColor="Black" ID="drpdwn_Packaging">
                                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                        <asp:ListItem Selected="True" Value="1">Loose</asp:ListItem>
                                                        <asp:ListItem Value="2">Bulk Pack</asp:ListItem>
                                                        <asp:ListItem Value="2">Retail Pack</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    &nbsp;&nbsp;Packing Conditions
                                                    <%--<asp:Image runat="server" ID="Image12" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                                        ToolTip="Please select packing conditions from the list, This selection is mandatory." />--%>
                                                </td>
                                                <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                    width: 25%; height: 20px;">
                                                    <asp:DropDownList runat="server" Width="150px" Font-Bold="true" Font-Names="tahoma"
                                                        Font-Size="X-Small" ForeColor="Black" ID="drpdwn_PackagingConditions">
                                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                        <asp:ListItem Value="1">Damaged</asp:ListItem>
                                                        <asp:ListItem Selected="True" Value="2">Not Damaged</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                        border-color: #C0C0C0; width: 25%; height: 20px;">
                                        &nbsp;&nbsp;Sample Collection Date &nbsp;<font size="1" color="red">*</font>
                                        <%--<asp:Image runat="server" ID="Image13" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                            ToolTip="Please select the date on which samples were collected.This date can be today or before today but can't be a future date, This field is mandatory." />--%>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        width: 25%; height: 20px;">
                                        <asp:TextBox onkeypress="return false;" ID="txtDate" Width="120px" runat="server"></asp:TextBox>
                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                            runat="server" TargetControlID="txtDate" WatermarkText="DD/MM/YYYY">
                                        </cc1:TextBoxWatermarkExtender>
                                        <asp:Image runat="server" ID="img_Cal" ToolTip="Click Here For Calender" ImageUrl="~/Images/cal1.jpg" />
                                        <cc1:CalendarExtender runat="server" ID="cal" Format="dd/MM/yyyy" TargetControlID="txtDate"
                                            PopupButtonID="img_Cal">
                                        </cc1:CalendarExtender>
                                        <br />
                                        <asp:RequiredFieldValidator ValidationGroup="gp1" runat="server" ID="rqd_Date" ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Date Required &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                            CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="txtDate"></asp:RequiredFieldValidator>
                                    </td>
                                    <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        width: 25%; height: 20px;">
                                        &nbsp;&nbsp;Sample Collection Time
                                        <%--<asp:Image runat="server" ID="Image14" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                            ToolTip="Please select the time at which samples were collected.This time can be today or before today but can't be a future time, This field is mandatory." />--%>
                                    </td>
                                    <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                        width: 25%; height: 20px;">
                                        <asp:DropDownList ID="drpHHFrom" runat="server">
                                            <asp:ListItem Text="01" Value="01"></asp:ListItem>
                                            <asp:ListItem Text="02" Value="02"></asp:ListItem>
                                            <asp:ListItem Text="03" Value="03"></asp:ListItem>
                                            <asp:ListItem Text="04" Value="04"></asp:ListItem>
                                            <asp:ListItem Text="05" Value="05"></asp:ListItem>
                                            <asp:ListItem Text="06" Value="06"></asp:ListItem>
                                            <asp:ListItem Text="07" Value="07"></asp:ListItem>
                                            <asp:ListItem Text="08" Value="08"></asp:ListItem>
                                            <asp:ListItem Text="09" Value="09"></asp:ListItem>
                                            <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                            <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                            <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="drpMMfrom" runat="server">
                                            <asp:ListItem Text="00" Value="00"></asp:ListItem>
                                            <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                            <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                            <asp:ListItem Text="45" Value="45"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="drpAPfrom" runat="server">
                                            <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                            <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                        </asp:DropDownList>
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
                                    <td colspan="4" align="center">
                                        <asp:Button runat="server" ID="btn_Submit" Width="70px" Text="SUBMIT" CssClass="button"
                                            OnClick="btn_Submit_Click" />
                                        &nbsp;&nbsp;
                                        <asp:Button runat="server" ID="btn_Cancel" Width="70px" Text="CANCEL" CssClass="button"
                                            OnClick="btn_Cancel_Click" />
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
