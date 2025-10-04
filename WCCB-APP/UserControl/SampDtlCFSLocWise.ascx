<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SampDtlCFSLocWise.ascx.cs"
    Inherits="UserControl_SampDtlCFSLocWise" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView ID="gvSampleDetails" runat="server" Width="100%" AllowPaging="false"
                PageSize="200" ShowFooter="false" AutoGenerateColumns="false" CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="SamID" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-HorizontalAlign="center"
                        HeaderStyle-HorizontalAlign="center" HeaderText="Sample ID" />
                    <asp:BoundField DataField="DESC" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-Wrap="true"
                        ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="Description" />
                    <asp:BoundField DataField="HS" ItemStyle-Width="23%" HeaderStyle-Width="23%" ItemStyle-Wrap="true"
                        ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="HS Code" />
                    <asp:BoundField DataField="Container" ItemStyle-HorizontalAlign="center" ItemStyle-Width="24%"
                        HeaderStyle-Width="24%" HeaderStyle-HorizontalAlign="center" HeaderText="Container Number(s)" />
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
