<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CHA_IMP_Details.ascx.cs"
    Inherits="UserControl_CHA_IMP_Details" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
    <tr id="TR_CHA" runat="server" visible="false">
        <td>
            <table width="100%" border="0" align="center" cellpadding="0" cellspacing="0">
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
        </td>
    </tr>
    <tr id="TR_IMP" runat="server" visible="false">
        <td>
            <table width="100%" border="0" align="center" cellpadding="0" cellspacing="0">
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
        </td>
    </tr>
</table>
