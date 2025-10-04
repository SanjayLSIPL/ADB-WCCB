<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PNOC.ascx.cs" Inherits="UserControl_PNOC" %>
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" ID="GV_PNOC" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                EmptyDataText="No Application(s) Found...">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Width="13%" ItemStyle-Width="13%">
                        <ItemTemplate>
                            <asp:Label ID="lblConsId" runat="server" Text='<%#Bind("AppID") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Bill of Entry" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                        <ItemTemplate>
                            <asp:Label ID="lblBOE" runat="server" Text='<%#Bind("BOE") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="HSCode" HeaderStyle-Width="13%" ItemStyle-Width="13%">
                        <ItemTemplate>
                            <asp:Label ID="lblHSCode" runat="server" Text='<%#Bind("HSCode") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                        <ItemTemplate>
                            <asp:Label ID="lblDESC" runat="server" Text='<%#Bind("DESC") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PNOC Report">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkPNOC" runat="server" Text="View PNOC" Font-Size="X-Small"
                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkNOC_Click" />
                            <asp:HiddenField ID="hdnPNOCProces" runat="server" Value='<%# Bind("PNOCProces") %>' />
                            <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("AppID")%>' />
                            <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' />
                            <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ItemCode")%>' />
                            <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HSCode")%>' />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>