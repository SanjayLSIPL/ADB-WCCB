<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PaymentApproveMessage.aspx.cs" Inherits="AO_PaymentApproveMessage"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Demand Draft Payment Detail</legend>
                    <table width="50%" align="center">
                        <tr>
                            <td align="center" style="width: 100%">
                                <asp:Label ID="lblMessage" runat="server" Font-Size="12pt"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
