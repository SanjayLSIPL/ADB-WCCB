<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabClarificationHistory.ascx.cs" Inherits="UserControl_LabClarificationHistory" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" EmptyDataText="No Lab Clarification History Found For This Consignment...!!!" runat="server" ID="gvLabClarify" 
            AutoGenerateColumns="False" CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Consignment ID" DataField="CID">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                  
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
