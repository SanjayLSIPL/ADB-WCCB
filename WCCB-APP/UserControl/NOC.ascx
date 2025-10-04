<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NOC.ascx.cs" Inherits="UserControl_NOC" %>
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" EmptyDataText="No Records available...!!!" runat="server" ID="gvNocDetails" 
            AutoGenerateColumns="False" CssClass="mGrid1" OnRowDataBound="gvNocDetails_RowDataBound" >
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Noc/Ncc Number" DataField="NOCNo">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    
                     <asp:BoundField HeaderText="Product" DataField="ItemDesc">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                       <%-- changes by mansi--%>
                    <%-- <asp:BoundField HeaderText="NOC Status" DataField="Status">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>--%>
                    <asp:TemplateField HeaderText="NOC Status">
                        <ItemTemplate>
                            <asp:Label ID="Labelstatus" Text='<%#Bind("Status") %>' runat="server"></asp:Label>
                            <br />
                             <asp:LinkButton Width="100px" ID="lnkPNOC" runat="server" Text="View PNOC || "
                                                        OnClick="lnkPNOC_Click" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True"/>

                             <asp:LinkButton Width="100px" ID="lnkNOC" runat="server" Text="View NOC"
                                                        OnClick="lnkNOC_Click" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                        Font-Bold="True" /> 

                                                    <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' />
                                                    <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HSCode")%>' />
                                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                                    <asp:HiddenField ID="hdnItem1" runat="server" Value='<%#Bind("ItemCode")%>' />
                                                    <asp:HiddenField ID="hdnpnocno" runat="server" Value='<%#Bind("pnocno")%>' />

                       </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:TemplateField>
                    <%-- End changes by mansi--%>
                     <asp:BoundField HeaderText="Date" DataField="date">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="AO/TO Remark" DataField="Remark">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                  
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>