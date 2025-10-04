<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="AppntmntHistory.aspx.cs" Inherits="Importer_AppntmntHistory" Title="Untitled Page" %>

<%@ Register Src="~/UserControl/AppntHistory.ascx" TagName="Appointment" TagPrefix="APH" %>
<%@ Register Src="~/UserControl/ConsignmentDetails.ascx" TagName="Cons" TagPrefix="CD" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset>
        <legend>Consignment Details</legend>
        <CD:Cons ID="conDetails" runat="server" />
    </fieldset>
    <fieldset>
        <legend>Appointment History</legend>
        <APH:Appointment ID="Appointment" runat="server" />
    </fieldset>
    <table width="100%">
        <tr>
            <td style="text-align: center;">
                <asp:Button ID="btnGoBack" runat="server" Text="Go Back" OnClick="btnGoBack_Click"
                    CssClass="button" Width="150px" />
            </td>
        </tr>
    </table>
</asp:Content>
