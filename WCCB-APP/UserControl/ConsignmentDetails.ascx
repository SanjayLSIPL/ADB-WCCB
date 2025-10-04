<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsignmentDetails.ascx.cs"
    Inherits="UserControl_ConsignmentDetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table id="tblMain" runat="server" width="100%" align="center" border="0">
    <%--<tr>
        <td align="left">
            <center>
                <legend>Custom House Agent (CHA) Detail(s)</legend>
            </center>
        </td>
    </tr>--%>
                    <tr>
    <td align="center">
        <asp:Label ID="lblKachaBI" ForeColor="Red" Font-Bold="true" Font-Size="14px" runat="server"></asp:Label> 
        <asp:Label ID="lblWithoutBOE" ForeColor="Red" Font-Bold="true" Font-Size="14px" runat="server"></asp:Label> 

    </td>
    </tr>
    <tr>
        <td style="width: 100%;">
            <%-- <asp:Panel runat="server" ID="pnl">
                <fieldset runat="server" id="Fieldset2" class="login">
                    <legend>Consignment Details</legend>--%>
            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                        border-width: 1px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;Consignment ID
                    </td>
                    <td align="left" style="border-style: solid solid none none; height: 25px; border-width: 1px;
                        border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_CID"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
                        border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Consignment Description
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px;
                        border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_ConsD"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                        border-width: 1px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;IGM Number
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                        border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_IGM"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; height: 25px; border-style: solid solid none none;
                        border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Import Purpose
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; height: 25px;
                        border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_ImpPur"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; height: 25px;
                        border-width: 1px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;Importer Name
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                        border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_ImpName"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none none;
                        height: 25px; border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Importer IE Code
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_ImpIE"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; border-width: 1px;
                        height: 25px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;Port Of Entry
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                        border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_PortE"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none none;
                        height: 25px; border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Mode Of Entry
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_ModeE"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border-style: solid solid none solid; border-width: 1px;
                        height: 25px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;Bill Of Entry Number
                    </td>
                    <td align="left" style="border-style: solid solid none none; border-width: 1px; height: 25px;
                        border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_Boe"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid none none;
                        height: 25px; border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Bill Of Entry Date
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid none none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_BoeD"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="bold" style="border: 1px solid #C0C0C0; width: 25%; height: 25px;">
                        &nbsp;Exporting Country
                    </td>
                    <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_SourceC"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid solid none;
                        height: 25px; border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Transit Country
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid solid none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lbl_TransitC"></asp:Label>
                    </td>
                </tr>
                <tr>
                   <td class="bold" align ="left" style="width: 25%; border-style: none none solid solid; height: 25px;
                        border-width: 1px; border-color: #C0C0C0;">
                        &nbsp; Application Type
                    </td>
                    <td  align ="left" style="width: 25%; border-style: solid solid solid none; height: 25px;
                        border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;<asp:Label runat="server" ID="lblAppType"></asp:Label></td>
                    <td align="left" class="bold" style="width: 25%; border-style: solid solid solid none;
                        height: 25px; border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;IGM/Arrival Date
                    </td>
                    <td align="left" style="width: 25%; border-style: solid solid solid none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lblIGMDATE"></asp:Label>
                    </td>
                </tr>
                <tr id="TR_ReImport" runat="server" visible="false">
                    <td align="left" class="bold" 
                        style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; width: 25%; height: 25px;">
                        &nbsp;Purpose of Re-Import
                    </td>
                    <td align="left" style="border-style: none solid solid none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0; width: 25%;">
                        &nbsp;
                        <asp:Label runat="server" ID="lblPrpseReImport"></asp:Label>
                    </td>
                    <td align="left" class="bold" style="width: 25%; border-style: none solid solid none;
                        height: 25px; border-width: 1px; border-color: #C0C0C0;">
                        &nbsp;Reason of Re-Import
                    
                    </td>
                    <td align="left" style="width: 25%; border-style: none solid solid none; border-width: 1px;
                        height: 25px; border-color: #C0C0C0;">
                        &nbsp;
                        <asp:Label runat="server" ID="lblRsionReImport"></asp:Label>
                    </td>
                </tr>
            </table>
            <%-- </fieldset>
            </asp:Panel>--%>
        </td>
    </tr>
</table>
