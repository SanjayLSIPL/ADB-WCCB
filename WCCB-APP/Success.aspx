<%@ Page Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="Success.aspx.cs" Inherits="Success"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <br />
    <br />
    <br />
    <br />
    <div align="center" style="width: 100%; height: 600px;">
        <div align="center" runat="server" style="border: 1px solid #006400; height: 100px;
            background-color: #C1FFC1; width: 95%; vertical-align: middle; font-family: Tahoma;
            font-size: smaller; font-weight: bold; color: #006400;">
            <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="center" style="width: 10%; vertical-align: middle;">
                        <br />
                        <br />
                        <img alt="image" width="60px" height="60px" src="Images/correct.png" />
                    </td>
                    <td align="left" style="width: 90%; vertical-align: middle;">
                        <asp:Label runat="server" ID="lbl_MSG" Font-Bold="True" Font-Size="Small"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <br />
        <asp:LinkButton runat="server" ID="lnk_Home" Font-Names="tahoma" Font-Bold="true"
            OnClick="lnk_Home_Click" Font-Size="X-Small" Text="Go Home"></asp:LinkButton>
    </div>
</asp:Content>
