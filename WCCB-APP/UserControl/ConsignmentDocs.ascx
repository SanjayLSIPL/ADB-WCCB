<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsignmentDocs.ascx.cs"
    Inherits="UserControl_ConsignmentDocs" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView runat="server" ID="grd_Docs" Width="100%" AutoGenerateColumns="False"
                CssClass="mGrid2" OnRowDataBound="grd_Docs_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Document Name">
                        <ItemTemplate>
                            &nbsp;
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("DOC") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle Height="25px" HorizontalAlign="Center" Width="30%" />
                        <ItemStyle Height="20px" HorizontalAlign="Left" Width="30%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Document URL">
                        <ItemTemplate>
                            <asp:HiddenField runat="server" ID="hdn_DocName" Value='<%# Bind("URL") %>' />
                            <asp:LinkButton runat="server" Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Text="View Document" ID="lnk_DOCURL" OnClick="lnk_DOCURL_Click"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Document Type">
                        <ItemTemplate>
                            <asp:Label ID="lbl_URL" runat="server" Text='<%# Bind("CD") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Visible To Lab">
                        <ItemTemplate>
                            <asp:Label ID="lbl_VTL" runat="server" Text='<%# Bind("VL") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>

                    <asp:BoundField HeaderText="Uploaded On" DataField="DT">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
