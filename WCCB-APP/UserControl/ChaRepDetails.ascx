<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ChaRepDetails.ascx.cs"
    Inherits="UserControl_ChaRepDetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="grd_ChaRep" AutoGenerateColumns="False"
                CssClass="mGrid1" onrowdatabound="grd_ChaRep_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Name" DataField="NM">
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Designation" DataField="DGN">
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Mobile" DataField="CNT">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Address" DataField="ADR">
                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Photo ID">
                        <ItemTemplate>
                            <asp:HiddenField runat="server" ID="hdn_ID" Value ='<%#Bind("ID")%>' />
                            <%--<asp:LinkButton runat="server" ID="lnk_PhotoID" Text="View ID" OnClick="btnView_Click"
                                Font-Bold="true" Font-Names="Tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>--%>
                            <asp:HyperLink ID="hypDoc" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True">View ID</asp:HyperLink>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
