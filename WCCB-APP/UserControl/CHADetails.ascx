<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CHADetails.ascx.cs" Inherits="UserControl_CHADetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table id="tbl_Details" runat="server" width="100%" border="0" align="center" cellpadding="0"
    cellspacing="0">
    <tr>
        <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
            width: 25%; height: 25px;" class="bold">
            CHA/Company Name [License No.]
        </td>
        <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
            <asp:Label ID="lblCHACoName" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
            License Issue Location
        </td>
        <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblIssueLocation" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            License Valid From
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblValidFrom" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px; width: 25%" class="bold">
            License Valid Upto
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblValidUpto" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Office Address
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblAdd" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            City
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblCity" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            State
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblState" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Pin
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblPin" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Telephone Number(s)
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblTel" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Fax number(s)
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblFax" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Mobile Number
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblMobile" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Email Address
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblCHAEmail" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Primary Port
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblPrimary" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Alternate Port
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lblAlter" runat="server"></asp:Label>
        </td>
    </tr>
</table>
<table width="100%" runat="server" visible="false" id="Tbl_Empty" runat="server">
    <tr>
        <td style="border: 1px solid #C0C0C0; width: 100%; font-size: small; font-weight: bold;
            color: #000000; text-align: center; padding-left: 5px;" align="center">
            This Application Is Filled By Importer - No Custom House Agent Details Available For It
        </td>
    </tr>
</table>
