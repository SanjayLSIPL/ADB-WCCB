<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SmplVisualInsp.ascx.cs"
    Inherits="UserControl_SmplVisualInsp" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table id="tbl_Details" runat="server" width="100%" border="0" align="center" cellpadding="0"
    cellspacing="0">
    <tr>
        <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
            width: 25%; height: 25px;" class="bold">
            Inspection Officer Name
        </td>
        <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
            <asp:Label ID="lbl_InsName" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
            Inspection Date
        </td>
        <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_IndDT" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Packaging Type
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_PckType" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px; width: 25%" class="bold">
            Packaging Conditions
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_PckCond" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Special Conditions
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_SpclCond" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Remarks On Special Conditions
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_RemSPCL" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Labelling
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Labelling" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Remarks On Labelling
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_RemLabel" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Damages(If Any)
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Damages" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Remarks On Damages
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_RemDmgs" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Container No.
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblContnrNo" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Remarks On Damages
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblContnrNoRmrk" runat="server"></asp:Label>
        </td>
    </tr>
</table>
