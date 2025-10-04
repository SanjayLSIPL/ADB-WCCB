<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProducDtlsCFSLocWise.ascx.cs" Inherits="UserControl_ProducDtlsCFSLocWise" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="grd_Products" AutoGenerateColumns="False"
                CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Products Description" DataField="PRD">
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Manufacturer" DataField="MNF">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Exporter" DataField="ExpDtl">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Quantity" DataField="QT">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Units" DataField="UNIT">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Invoice Value" DataField="INV">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                        <HeaderStyle HorizontalAlign="Center" Width="13%" />
                        <ItemStyle HorizontalAlign="Center" Width="13%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="No. of Packages" DataField="PKGN">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Type of Package" DataField="PKGT">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Country of Origin" DataField="COPM">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>