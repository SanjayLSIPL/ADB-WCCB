<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="DailyStatusReport.aspx.cs" Inherits="Admin_DailyStatusReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="1" cellspacing="0">
        <tr>
            <td align="right">
                <asp:ScriptManager ID="script" runat="server">
                </asp:ScriptManager>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>DAILY STATUS REPORT</legend>
                    <asp:Label ID="FromTo" runat="server" Visible="false"></asp:Label>
                    <div id="DIV_DSR" runat="server">
                    </div>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
