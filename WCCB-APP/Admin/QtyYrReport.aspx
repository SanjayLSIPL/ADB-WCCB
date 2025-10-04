<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="QtyYrReport.aspx.cs" Inherits="Admin_QtyYrReport" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset runat="server" id="Fieldset2" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">Report On Quantity Of Imports From Begining Till Date</legend>
        <table runat="server" id="Tbl_cha" width="100%" border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td colspan="2">
                    <asp:GridView runat="server" ShowFooter="true" ID="grd_QtySummary" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" OnRowDataBound="grd_QtySummary_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="c2" HeaderText="c2">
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
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                            <asp:BoundField DataField="c7" HeaderText="c7">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Right" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="font-family: Tahoma; font-size: smaller; font-weight: bold; font-style: italic;
                    color: #000000">
                    *Start Date :
                    <asp:Label runat="server" ID="lbl_Start"></asp:Label> <br />
                    **All data is in Metric Tons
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
