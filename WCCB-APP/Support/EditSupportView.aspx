<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="EditSupportView.aspx.cs" Inherits="Support_EditSupportView" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/VisualInspectionHistory.ascx" TagName="VIH" TagPrefix="HISTORY" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<%@ Register Src="~/UserControl/ScrutinyByAo.ascx" TagName="Scrutiny" TagPrefix="SCR" %>
<%@ Register Src="~/UserControl/PaymentDetails.ascx" TagName="Payment" TagPrefix="PMT" %>
<%@ Register Src="~/UserControl/EditConsignmentDetail.ascx" TagName="Edit" TagPrefix="ECD" %>
<%@ Register Src="~/UserControl/EditCFSLocations.ascx" TagName="CFS" TagPrefix="ECFS" %>
<%@ Register Src="~/UserControl/EditProductDetails.ascx" TagName="EditPrd" TagPrefix="EPrd" %>
<%--Add by Nandan Rai date 05/11/2015 for using Re-Appoiment--%>
<%@ Register Src="~/UserControl/Re-Appointment.ascx" TagName="Re_Appointment" TagPrefix="RAP" %>
<%@ Register Src="~/UserControl/DuplicateBOE.ascx" TagName="DblctBOE" TagPrefix="DCDBOE" %>
<%--End Nandan Rai--%>




<asp:Content ID="Content2" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    
   <asp:UpdatePanel ID="UpdPnl" runat="server">
        <ContentTemplate>

    
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Custom House Agent's Details</legend>
                    <cha:chadetails runat="server" ID="CHA" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%; padding-left: 10px;">
                <asp:LinkButton ID="lnkCFSLoc" runat="server" PostBackUrl="~/Support/EditSupportView.aspx?ID=CFS" Text="Edit CFS Location" Width="150px" Font-Bold="True"></asp:LinkButton>
            </td>
        </tr>
        <tr id="trCFS" runat="server">
            <td style="width: 100%;">

                <fieldset runat="server" id="Fieldset10" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Edit CFS Location
                        <span style="text-align: center; font-weight: 300;"></span>

                    </legend>
                    <ECFS:CFS ID="EditCFS" runat="server" />

                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Basic Consignment Details
                        <span style="text-align: center; font-weight: 300;"></span>
                        <asp:LinkButton ID="btnBasicEdit" runat="server" PostBackUrl="~/Support/EditSupportView.aspx?ID=B" Text="Edit" Width="29px" Font-Bold="True"></asp:LinkButton>
                    </legend>
                    <CD:ConsignmentDetails ID="ConD" runat="server" />
                </fieldset>
            </td>
        </tr>
          <%------- *****************  Add by nandan rai date 05/11/2015 **************************************--%>
        <tr>
            <td>
                  <fieldset runat="server" id="FieldsetAssign" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">Approved re-appointments</legend>
                <RAP:Re_Appointment ID="UrsApp" runat="server"></RAP:Re_Appointment>
                      </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                  <fieldset runat="server" id="FieldDuplcate" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">duplicate BOE with Active option</legend>
                <DCDBOE:DblctBOE ID="DblBOE" runat="server"></DCDBOE:DblctBOE>
                      </fieldset>
            </td>
        </tr>
        <%----- **********************  End Nandan Rai ***********************************************--%>
        <tr id="trEditCD" runat="server">
            <td style="width: 100%;">

                <fieldset runat="server" id="Fieldset9" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Edit Basic Consignment Details
                
                    </legend>
                    <ECD:Edit ID="EditConsignmentDetails" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">
                        <asp:Label ID="ConPrdDtl" runat="server" Text="Consignment Product(s) Details"></asp:Label>
                    </legend>
                    <%--  <PRD:ConsignmentPRD runat="server" ID="prd" />--%>
                    <EPrd:EditPrd runat="server" ID="prd"></EPrd:EditPrd>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Consignment Document Details </legend>
                    <CDocs:ConsignmentDocs runat="server" ID="Cdocs" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset5" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">CHA's Representative For Sampling Details </legend>
                    <REP:CHAREP runat="server" ID="CHAREP" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Scrutiny By Authorized Officer Details</legend>
                    <SCR:Scrutiny runat="server" ID="scrutiny" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset6" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Clarification History</legend>
                    <CLAR:Clarification runat="server" ID="ghg" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Payment Details</legend>
                    <PMT:Payment ID="pmtDtls" runat="server" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset8" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Visual Inspection History</legend>
                    <HISTORY:VIH runat="server" ID="history" />
                </fieldset>
            </td>
        </tr>

    </table>
</ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
