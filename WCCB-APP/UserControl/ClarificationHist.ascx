<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ClarificationHist.ascx.cs"
    Inherits="UserControl_ClarificationHist" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" EmptyDataText="No Clarification History Found For This Consignment...!!!" runat="server" ID="grd_Clarification" AutoGenerateColumns="False"
                CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Date Of Clarification" DataField="DT">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Clarification By" DataField="CLRBY">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                 <%--   <asp:BoundField HeaderText="Product(s)" DataField="PRD">
                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                    </asp:BoundField>--%>
                    <asp:BoundField HeaderText="Remarks" DataField="CLR">
                        <HeaderStyle HorizontalAlign="Center" Width="30%" />
                        <ItemStyle HorizontalAlign="Center" Width="30%" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
