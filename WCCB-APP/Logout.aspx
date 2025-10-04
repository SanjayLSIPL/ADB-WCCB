<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Logout.aspx.cs"
    Inherits="Logout" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Food Import Clearance System</legend>
                    <table width="100%">
                        <tr>
                            <td style="width: 100%; font-style: italic; font-family: 'Times New Roman', Times, serif;
                                font-size: small; font-weight: bold; color: #000000;">
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <center>
                                    <asp:Image runat="server" ID="img" AlternateText="image" ImageUrl="~/Images/Logout.png" />
                                    <br />
                                    <br />
                                    THANK YOU FOR USING FOOD IMPORT CLEARANCE SYSTEM
                                    <br />
                                    <br />
                                    YOU HAVE BEEN LOGGED OUT, TO LOG IN AGAIN
                                    <asp:HyperLink runat="server" ID="lnk_Redirection" NavigateUrl="AOLogin.aspx" Font-Bold="true"
                                        Font-Size="X-Small" Font-Names="tahoma" Text="CLICK HERE"></asp:HyperLink>
                                    <br />
                                    <br />
                                    OR PROVIDE US YOUR VALUABLE FEEDBACK ABOUT YOUR USER EXPERIENCE IN FOOD IMPORT CLEARANCE
                                    SYSTEM
                                    <asp:HyperLink runat="server" ID="HyperLink1" NavigateUrl="Feedback.aspx" Font-Bold="true"
                                        Font-Size="X-Small" Font-Names="tahoma" Text="CLICK HERE"></asp:HyperLink></center>
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="font-family: Tahoma; font-size: x-small; font-weight: bold;
                                color: #003399">
                                Like Us On Facebook
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
