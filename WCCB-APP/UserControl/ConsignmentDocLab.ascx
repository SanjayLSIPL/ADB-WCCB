<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsignmentDocLab.ascx.cs" Inherits="UserControl_ConsignmentDocLab" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView runat="server" ID="grd_Docs" Width="100%" AutoGenerateColumns="False"
                CssClass="mGrid2" OnRowDataBound="grd_Docs_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Document Name">
                        <ItemTemplate>&nbsp;
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("DOC") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle Height="25px" HorizontalAlign="Center" Width="20%" />
                        <ItemStyle Height="20px" HorizontalAlign="Left" Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Document URL">
                        <ItemTemplate>
                            <asp:HiddenField runat="server" ID="hdn_DocName" Value='<%# Bind("URL") %>' />
                            <asp:HyperLink runat="server" Target="_blank" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                Text="View Document" ID="lnk_DOCURL"></asp:HyperLink>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Document Type">
                        <ItemTemplate>
                            <asp:Label ID="lbl_URL" runat="server" Text='<%# Bind("CD") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Uploaded On" DataField="DT">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Show To Lab">
                        <ItemTemplate>
                           <asp:CheckBox OnCheckedChanged="chk_DocID_OnCheckedChanged" AutoPostBack="true" runat="server" ID="chk_DocID" />
                           <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("ConsignmentID") %>' />
                           <asp:HiddenField runat="server" ID="hdn_DocID" Value='<%# Bind("ID") %>' />
                           <asp:HiddenField runat="server" ID="hdn_VL" Value='<%# Bind("VL") %>' />
                        </ItemTemplate>
                        
                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
