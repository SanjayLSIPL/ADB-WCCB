<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Summary.aspx.cs" Inherits="Admin_Summary" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Summary Report On Variations Of Various FICS Parameters</legend>
        <table runat="server" id="Tbl_cha" width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td align="right" style="width: 40%;">
                    Select Port Name
                </td>
                <td align="left" style="width: 60%;">
                    &nbsp;<asp:DropDownList runat="server" AutoPostBack="true" ID="drp_PortName" OnSelectedIndexChanged="drp_PortName_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="left">
                    <asp:Label runat="server" ID="lbl_Port" Font-Bold="True" Font-Names="Tahoma" Font-Size="Small"
                        ForeColor="Black"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView runat="server" ID="grd_Summary" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" OnRowDataBound="grd_Summary_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="slno" HeaderText="c1">
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="AA" HeaderText="c2">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="c3" HeaderText="c3">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="c4" HeaderText="c4">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="c5" HeaderText="c5">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="c6" HeaderText="c6">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="c7">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="c8">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="font-family: Trebuchet MS; font-size: small; color: Black;" colspan="2">
                    *Numbers,CTN,Packages,Liters Etc ;; **In Days
                </td>
            </tr>
        </table>
        <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
            background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
            font-weight: bold; color: #CC0066;">
            <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
        </div>
    </fieldset>
</asp:Content>
