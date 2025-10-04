<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleReturnApprov.aspx.cs" Inherits="AO_SampleReturnApprov" MaintainScrollPositionOnPostback="true"
    Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagName="CHACon" Src="~/UserControl/ConsignmentDetails.ascx" TagPrefix="CHACon" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <style>
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table width="100%">
        <tr id="TrConsignment" runat="server">
            <td align="left">
                <fieldset runat="server" id="Fieldset2" class="login">
                                <legend>Consignment Details</legend>
                                <CHACon:CHACon runat="server" ID="CHA_Con_Details" />
                </fieldset>
            </td>
        </tr>
    </table>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                <legend style="margin: 0;">Requested for collect the second sample </legend>
                 <table width="100%" align="center" border="0" cellpadding="0" cellspacing="0">
    <tr height="20px">
        <td width="25%" style="font-weight: bold; text-align: left; border-style: solid solid solid solid;
            border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
            SampleID
        </td>
        <td width="25%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; height: 25px; padding-left: 5px">
            <asp:Label runat="server" ID="lblSampleID"></asp:Label>
        </td>
        <td width="25%" style="font-weight: bold; text-align: left; border-style: solid solid solid none;
            border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
            Product
        </td>
        <td width="25%" style="text-align: left; border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; height: 25px; padding-left: 5px">
            <asp:Label runat="server" ID="lblProduct"></asp:Label>
        </td>
    </tr>
                <tr>
                    <td width="25%" style="font-weight: bold; font-weight: bold; text-align: left; border-style: none solid solid solid;
                        border-width: 1px; border-color: #C0C0C0; height: 25px; padding-left: 5px">
                        BillOfEntry
                    </td>
                    <td width="25%" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                        border-color: #C0C0C0; height: 25px; padding-left: 5px">
                        <asp:Label runat="server" ID="lblBOE"></asp:Label>
                    </td>
                    <td width="25%" style="font-weight: bold; font-weight: bold; text-align: left;
                        border-style: none solid solid none; height: 25px; border-width: 1px; border-color: #C0C0C0;
                        padding-left: 5px">
                        BillOfEntryDate
                    </td>
                    <td width="25%" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                        border-color: #C0C0C0; height: 25px; padding-left: 5px">
                        <asp:Label runat="server" ID="lblBOEDate"></asp:Label>
                    </td>
                </tr>
        <tr>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                Inspected By
            </td>
            <td width="25%" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                border-color: #C0C0C0; height: 25px; padding-left: 5px">
                <asp:Label runat="server" ID="lblInspectedby"></asp:Label>
            </td>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none solid solid none;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                Inspected Date
            </td>
            <td width="25%" style="text-align: left; border-style: none solid solid none; border-width: 1px;
                border-color: #C0C0C0; height: 25px; padding-left: 5px">
                <asp:Label runat="server" ID="lblInspecteddate"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                NOC Date
            </td>
            <td width="25%" style="text-align: left; border-style: none none solid solid; border-width: 1px;
                border-color: #C0C0C0; height: 25px; padding-left: 5px">
                <asp:Label runat="server" ID="lblNocDate"></asp:Label>
            </td>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                NOC Remarks
            </td>
            <td width="25%" style="text-align: left; border-style: none solid solid solid; border-width: 1px;
                border-color: #C0C0C0; height: 25px; padding-left: 5px">
                <asp:Label runat="server" ID="lblNocRmks"></asp:Label><br />
            </td>
        </tr>
        <tr>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                Remarked By User
            </td>
            <td width="25%" style="text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                <asp:Label runat="server" ID="lblRmkbyUser"></asp:Label>
            </td>
             <td width="25%" style="font-weight: bold; text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                Requested Date
            </td>
            <td width="25%" style="text-align: left; border-style: none solid solid solid; border-width: 1px;
                border-color: #C0C0C0; height: 25px; padding-left: 5px">
                <asp:Label runat="server" ID="lblRequestedDate"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4" width="100%" height="10px" style="text-align: left; border-style: none solid solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
            </td>
        </tr>
        <tr>
            <td width="25%" width="25%" style="font-weight: bold; text-align: left; border-style: none none solid solid;
                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                Sample Collected By
            </td>
            <td width="25%" width="25%" style="text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtSamCollctedBy" runat="server" Width="200px" Height="30px" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Common"
                    Display="Dynamic" ControlToValidate="txtSamCollctedBy" ErrorMessage="Please enter sample collectedby name."
                    CssClass="Error"></asp:RequiredFieldValidator>
            </td>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none none solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                Sample Return Date
            </td>
            <td width="25%"  style="text-align: left; border-style: none solid solid solid;
                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtSamCollctedByDate" runat="server" onkeypress="return false;"
                    onpaste="return false;" Width="130px" Height="20px"></asp:TextBox>
                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server" TargetControlID="txtSamCollctedByDate"
                    WatermarkCssClass="TextWatermarkCss" WatermarkText="dd/MM/yyyy">
               </cc1:TextBoxWatermarkExtender>
                <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtSamCollctedByDate">
               </cc1:CalendarExtender>
                <asp:RequiredFieldValidator ID="reqField5" runat="server" ValidationGroup="Common"
                    Display="Dynamic" ControlToValidate="txtSamCollctedByDate" ErrorMessage="Please enter sample Collecton Date."
                    CssClass="Error"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td colspan="4" width="100%" height="25px" style="text-align: left; border-style: none solid solid solid;
                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
            </td>
        </tr>
        <tr>
            <td width="25%" style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                Remarks
            </td>
            <td colspan="3" width="75%" style="text-align: left; border-style: none none solid none;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                <asp:TextBox ID="txtRemarks" runat="server" Width="80%" MaxLength="200" TextMode="MultiLine"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Common"
                    Display="Dynamic" ControlToValidate="txtRemarks" ErrorMessage="Please enter remarks."
                    CssClass="Error"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td colspan="4">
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
            <td width="100%" colspan="4" style="font-weight: bold; text-align: center; border-style: none solid solid solid;
                border-width: 1px; height: 25px; border-color: #C0C0C0; padding-left: 5px">
                <asp:Button ID="btnApprov" runat="server" Width="70px" CssClass="button" Text="Approve"
                    OnClick="btnApprov_Click" ValidationGroup="Common" />
                <asp:Button ID="btnCancel" runat="server" Width="70px" CssClass="button" Text="Cancel"
                    OnClick="btnCancel_Click" CausesValidation="false" />
            </td>
        </tr>
    </table>
    </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
