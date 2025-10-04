<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ErrorIn.aspx.cs" Inherits="ErrorIn" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <br />
    <br />
    <br />
    <br />
    <table width="100%">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset3" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 5px; padding-right: 5px;">
                    <legend style="margin: 0;">MESSAGE FROM THE PAGE </legend>
                    <div align="center" style="width: 100%; height: 600px;">
                        <div id="Div1" align="center" runat="server" style="border: 1px dotted #800000; height: 80px;
                            background-color: #FFC1C1; width: 95%; vertical-align: middle; font-family: Tahoma;
                            font-size: smaller; font-weight: bold; color: #800000;">
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="center" style="width: 10%; height: 80px; vertical-align: middle;">
                                        <img alt="image" width="60px" height="60px" src="Images/error.png" />
                                    </td>
                                    <td align="left" style="width: 90%; height: 80px; vertical-align: middle;">
                                        <asp:Label runat="server" ID="lbl_MSG" Font-Bold="True" Font-Size="Small"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <br />
                        <br />
                        <asp:LinkButton runat="server" ID="lnk_Home" Font-Names="tahoma" Font-Bold="true"
                            Font-Size="X-Small" Text="Go Home" OnClick="lnk_Home_Click"></asp:LinkButton>
                    </div>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
