<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RejRecommClarification.ascx.cs" Inherits="UserControl_RejRecommClarification" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="grd_Clarification" AutoGenerateColumns="False" EmptyDataText="No Clarification Found..!"
                CssClass="mGrid1"  OnRowDataBound="grd_Clarification_RowDataBound">
                <Columns>

                    <asp:BoundField HeaderText="Remark By AO" DataField="AORemark">
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Remark By Inspector" DataField="InspectorRemark">
                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Document">
                        <ItemTemplate>

                            <asp:HyperLink ID="hlnk_prddocview" runat="server" Visible="true" Text="View" Font-Size="X-Small" Font-Names="tahoma"
                                ForeColor="#3B5998" Target="_blank" Font-Bold="True" NavigateUrl='<%# Eval("RequiredDoc") %>'></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Created On" DataField="CreatedOn">
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Updated On" DataField="UpdatedOn">
                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                    </asp:BoundField>
                    



                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
