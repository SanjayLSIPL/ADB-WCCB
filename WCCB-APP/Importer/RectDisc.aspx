<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="RectDisc.aspx.cs" Inherits="Importer_RectDisc" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%">
        <tr>
            <td>
                <fieldset>
                    <legend>List of NOC Application(s) for which Discrepancies were Reported</legend>
                    <asp:GridView ID="gridRectDisc" runat="server" CssClass="mGrid1" EmptyDataText="Zero Applications are available in this bin at this time"
                        PageSize="10" AllowPaging="True" AutoGenerateColumns="false" 
                        onrowdatabound="gridRectDisc_RowDataBound">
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
                                            <asp:TemplateField HeaderText="Company Name" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpName" runat="server" Text='<%#Bind("ComapnyName") %>'></asp:Label>
                                                </ItemTemplate>                                              
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Product Desc" DataField="PrdDesc" ItemStyle-Font-Bold="true"
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="15%" HeaderStyle-Width="15%" />
                                            <asp:BoundField HeaderText="Inspector" DataField="InspOfficerName">
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" Font-Bold="true" Font-Size="X-Small" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="CFSLocation">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                                    <asp:HiddenField ID="hdnItemCode" runat="server" Value='<%#Bind("ItemCode") %>' />
                                                    <asp:HiddenField ID="hdnConsId" runat="server" Value='<%#Bind("ConsignmentID") %>' />
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="18%" />
                                                <ItemStyle HorizontalAlign="Center" Width="18%" Font-Size="X-Small" Font-Bold="true"/>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Rectifiable Discrepancy" ItemStyle-Font-Size="X-Small" DataField="RectDisc" ItemStyle-Font-Bold="true">
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="linkProcess" OnClick="linkProcess_Click" Text="Process"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                        CausesValidation="false">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                <ItemStyle HorizontalAlign="Center" Width="8%" Font-Size="X-Small" Font-Bold="true" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="79%" />
                                <ItemStyle HorizontalAlign="Center" Width="79%" />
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
