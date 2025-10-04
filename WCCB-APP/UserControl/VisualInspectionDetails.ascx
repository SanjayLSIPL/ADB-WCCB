<%@ Control Language="C#" AutoEventWireup="true" CodeFile="VisualInspectionDetails.ascx.cs"
    Inherits="UserControl_VisualInspectionDetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table align="left" width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td style="border: 1px solid #C0C0C0; width: 25%; height: 25px;" class="bold">
            &nbsp;Inspected By
        </td>
        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_Inspector"></asp:Label>
        </td>
        <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; width: 25%; height: 25px;">
            &nbsp;Inspected On
        </td>
        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_InspectedOn"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Inspected At time
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_InspectedAt"></asp:Label>
        </td>
        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;Visual Inspection Updated On
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_VIUpdatedon"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Special Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_SpecialCond"></asp:Label>
        </td>
        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;Remarks On Special Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_RemSpcl"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Physical Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_PhyCond"></asp:Label>
        </td>
        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;Remarks On Physical Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_RemPhy"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Labelling Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_Label"></asp:Label>
        </td>
        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;Remarks On Labelling Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_RemLabel"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Packing Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_PackingCond"></asp:Label>
        </td>
        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;Packing Type
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_PackType"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Damages
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_Damage"></asp:Label>
        </td>
        <td class="bold" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;Remarks On Damages Conditions
        </td>
        <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;">
            &nbsp;<asp:Label runat="server" ID="lbl_RemDamage"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
            width: 25%; height: 25px;" class="bold">
            &nbsp;Remarks On Visual Inspection
        </td>
        <td colspan="3" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            width: 75%;">
            &nbsp;<asp:Label runat="server" ID="lbl_FinalRemask"></asp:Label>
        </td>
    </tr>
</table>
