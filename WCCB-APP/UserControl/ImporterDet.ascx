<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ImporterDet.ascx.cs" Inherits="UserControl_ImporterDet" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table id="tbl_Details" runat="server" width="100%" border="0" align="center" cellpadding="0"
    cellspacing="0">
    <tr>
        <td height="20" align="left" style="border: 1px solid #C0C0C0; padding-left: 5px;
            width: 25%; height: 25px;" class="bold">
            IE Code
        </td>
        <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;">
            <asp:Label ID="lbl_IEc" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; width: 25%; height: 25px;" class="bold">
            Importer Name
        </td>
        <td width="25%" align="left" style="border-style: solid solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_ImporterName" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            IE Code Issued On
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_IssueDate" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px; width: 25%" class="bold">
            IE Code Issued From
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_IssuedFrom" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Office Address
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Add" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            City
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_City" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            State
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_State" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Pin
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Pin" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Telephone Number(s)
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Tel" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Fax number(s)
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Fax" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td height="20" align="left" style="border-style: none solid solid solid; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px; width: 25%" class="bold">
            Mobile Number
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Mobile" runat="server"></asp:Label>
        </td>
        <td align="left" style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
            padding-left: 5px; height: 25px;" class="bold">
            Email Address
        </td>
        <td width="25%" align="left" style="border-style: none solid solid none; border-width: 1px;
            border-color: #C0C0C0; padding-left: 5px; height: 25px;">
            <asp:Label ID="lbl_Email" runat="server"></asp:Label>
        </td>
    </tr>
</table>
