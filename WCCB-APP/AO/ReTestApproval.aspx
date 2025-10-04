<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ReTestApproval.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="AO_ReTestApproval"
    Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Src="~/UserControl/CHADetails.ascx" TagName="chadetails" TagPrefix="cha" %>
<%@ Register Src="~/UserControl/VisualInspectionDetails.ascx" TagName="VisualInsp"
    TagPrefix="VI" %>
<%@ Register Src="~/UserControl/AnalysisDetails.ascx" TagName="Analysis" TagPrefix="ANA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset5" style="padding-top: 2px; padding-bottom: 2px;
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
                    <legend style="margin: 0;">Comodity Importer's Details</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td align="left" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;" class="bold">
                                &nbsp;Container Nos
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_VesselName" runat="server"></asp:Label></td>
                            <td align="left" class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;" class="bold">
                                &nbsp;Custom House Agent Name
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_ChaName" runat="server"></asp:Label></td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;" class="bold">
                                &nbsp;IE Code
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_IECode" runat="server"></asp:Label></td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;Importer Name
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_ImporterName" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;" class="bold">
                                &nbsp;Consignment ID
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_AppNo" runat="server"></asp:Label></td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;Applied On Date
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_AppDT" runat="server"></asp:Label></td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;" class="bold">
                                &nbsp;Bill Of Entry No
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_BOE" runat="server"></asp:Label></td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;" class="bold">
                                &nbsp;Bill Of Entry Date
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lbl_BOEDate" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 25%; height: 25px;" class="bold">
                                &nbsp;Import Type
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                                &nbsp;<asp:Label ID="lblImpType" runat="server"></asp:Label></td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                            </td>
                            <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 25%; height: 25px;">
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Visual Inspection Details</legend>
                    <VI:VisualInsp runat="server" ID="vis" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Sample(s) Analysis Details</legend>
                    <ANA:Analysis runat="server" ID="Analysis" />
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset36" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">User Remarks for ReTest</legend>
                    <table style="width: 100%;" cellpadding ="0" cellspacing ="0">
                        <tr>
                             <td class="bold" style="border: 1px solid #C0C0C0; width: 25%;" height ="25px">
                                &nbsp;User Remarks
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; width: 75%;">
                                &nbsp;<asp:Label ID="lbluserRmarks" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
               </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset4" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Retest Approval Options</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                    
                       
                    
                        <tr>
                            <td class="bold" style="border: 1px solid #C0C0C0; width: 25%;">
                                &nbsp;Remarks
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                width: 75%;">
                                &nbsp;<asp:TextBox runat="server" ID="txt_Remarks" TextMode="MultiLine" Width="95%"
                                    CssClass="textEntry1" Height="25px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0">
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
                            <td align="center" colspan="2" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Approve" Width="60px" CssClass="button" 
                                    Text="Approve" onclick="btn_Approve_Click" />&nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_reject" Width="60px" CssClass="button" 
                                    Text="Reject" onclick="btn_reject_Click" />&nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" 
                                    Text="Cancel" onclick="btn_Cancel_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
