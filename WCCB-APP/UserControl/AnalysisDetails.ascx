<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AnalysisDetails.ascx.cs"
    Inherits="UserControl_AnalysisDetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="grd_Products" EmptyDataText="No Analysis Details Found...!!!"
                AutoGenerateColumns="False" CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Sample ID" DataField="SAM">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Lab Code" DataField="LCD">
                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Dispatched On" DataField="DISDT">
                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Received On" DataField="RECVD">
                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Analysis Expected Start Date" DataField="EXPSDT">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Analysis Expected End Date" DataField="EXPEDT">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Analysis Start Date" DataField="STDT">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="ENDT" HeaderText="Analysis End Date">
                        <HeaderStyle Width="10%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="RES" HeaderText="Result">
                        <HeaderStyle Width="7%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Report">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="lnk_Report" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Font-Bold="True" Target="_blank" Text="View Report" NavigateUrl='<%# Bind("REPORT") %>'></asp:HyperLink>
                            <%--<asp:LinkButton runat="server" ID="lnk_Report" Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma" Text="View Report" PostBackUrl='<%# Bind("REPORT") %>'></asp:LinkButton>
                             <asp:Label ID="Label2" runat="server" Text='<%# Bind("REPORT") %>'></asp:Label>--%>
                        </ItemTemplate>
                        <HeaderStyle Width="6%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="LabName" HeaderText="Lab Name">
                        <HeaderStyle Width="10%" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
