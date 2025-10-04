<%@ Control Language="C#" AutoEventWireup="true" CodeFile="VisualInspectionHistory.ascx.cs" Inherits="UserControl_VisualInspectionHistory" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
 
    <tr>
        <td>

        </td>
    </tr>
    <tr>
        <td>
             <asp:GridView Width="100%" EmptyDataText="No Visual Inspection History Found For This Consignment...!!!" runat="server" ID="grd_Clarification" AutoGenerateColumns="False"
                CssClass="mGrid1" OnRowDataBound="grd_Clarification_RowDataBound">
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
                     <asp:BoundField HeaderText="CFSLocation " DataField="CFSLocation">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Inspection Date" DataField="DT">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Inspector Name" DataField="INSBY">
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Remarks" DataField="REM">
                        <HeaderStyle HorizontalAlign="Center" Width="35%" />
                        <ItemStyle HorizontalAlign="Center" Width="35%" />
                    </asp:BoundField>
                   <%-- changes by mansi--%>
                   <%-- <asp:BoundField HeaderText="Status" DataField="Status">
                        <HeaderStyle HorizontalAlign="Center" Width="35%" />
                        <ItemStyle HorizontalAlign="Center" Width="35%" />
                    </asp:BoundField>--%>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="Labelstatus" Text='<%#Bind("Status") %>' runat="server"></asp:Label>
                            <br />

                            <asp:HyperLink runat="server" ID="lnk_Report" Font-Bold="true" Font-Names="tahoma"
                             Font-Size="X-Small" Text="View Report" Target="_blank" ForeColor="#3B5998"></asp:HyperLink>
                           <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%# Bind("rpt") %>' />

                       </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="35%" />
                        <ItemStyle HorizontalAlign="Center" Width="35%" />
                    </asp:TemplateField>
                    <%-- End changes by mansi--%>
                </Columns>
            </asp:GridView>
            
        </td>
    </tr>
</table>
