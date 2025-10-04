<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="RectFDDisc.aspx.cs" Inherits="Importer_RectFDDisc" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%">
        <tr>
            <td>
                <fieldset>
                    <legend>List of Update Discrepancy Details</legend>
                    <asp:GridView ID="gridRectifiedDiscDtls" runat="server" CssClass="mGrid1" AllowPaging="True"
                        AutoGenerateColumns="False" 
                        EmptyDataText="No Application found in this bin." 
                        onrowdatabound="gridRectifiedDiscDtls_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("ConsigmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridImp" runat="server" AutoGenerateColumns="false" Width="100%"
                                        EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:BoundField HeaderText="Importer" DataField="ComapnyName">
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="10%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Product Desc" DataField="PrdDesc" ItemStyle-Font-Bold="true"
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="15%" HeaderStyle-Width="15%" />
                                            <asp:BoundField HeaderText="Inspector" DataField="InspOfficerName">
                                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="8%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation">
                                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="8%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Discrepancy Reported" DataField="RemDisc">
                                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="12%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Discrepancy Update" DataField="DiscFxRmk">
                                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="12%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Discrepancy Status" DataField="STATUS">
                                                <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="6%" />
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Date Of Rectification" DataField="DiscFxDt">
                                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="8%" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="80%" />
                                <ItemStyle HorizontalAlign="Center" Width="80%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
