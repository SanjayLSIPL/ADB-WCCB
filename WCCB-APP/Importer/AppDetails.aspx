<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="AppDetails.aspx.cs" Inherits="Importer_AppDetails" Title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControl/VisualInspectionHistory.ascx" TagName="VIH" TagPrefix="HISTORY" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="ConsignmentDetails"
    TagPrefix="CD" %>
<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<%@ Register Src="~/UserControl/ChaRepDetails.ascx" TagName="CHAREP" TagPrefix="REP" %>
<%@ Register Src="~/UserControl/ConsignmentDocs.ascx" TagName="ConsignmentDocs" TagPrefix="CDocs" %>
<%@ Register Src="~/UserControl/ClarificationHist.ascx" TagName="Clarification" TagPrefix="CLAR" %>
<%@ Register Src="~/UserControl/ScrutinyByAo.ascx" TagName="Scrutiny" TagPrefix="SCR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
<table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
       
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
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
                    <legend style="margin: 0;"> Representative For Sampling Details </legend>
                    <REP:CHAREP runat="server" ID="CHAREP" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset7" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Scrutiny By Authorized Officer Details</legend>
                    <SCR:Scrutiny runat="server" ID="scrutiny" />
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
    </table>
</asp:Content>

