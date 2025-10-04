<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="NOCs.aspx.cs" Inherits="CUSTOMS_NOCs" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of NOC Applications</legend>
                    <table width="100%">
                        <tr>
                            <td align="right" class="bold" style="width: 43%;">
                                Bill Of Entry Number
                            </td>
                            <td align="center" style="width: 15%;">
                                <asp:TextBox MaxLength="7" ToolTip="Seven digits numeric value only." onkeypress="return isNumberKey(event);"
                                    runat="server" ID="txt_BOE"></asp:TextBox>
                            </td>
                            <td align="left" style="width: 42%;">
                                <asp:Button runat="server" ID="btn_Find" Text="Search" Width="60px" CssClass="button"
                                    OnClick="btn_Find_Click" />
                                &nbsp;
                                <asp:Button runat="server" ID="Button1" Text="Show All" Width="60px" CssClass="button"
                                    OnClick="Button1_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </table>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView CssClass="mGrid1" EmptyDataText="No Records Are Available At This Time"
                                AllowPaging="True" PageSize="20" runat="server" ID="grd_ListNOCApps" Width="100%"
                                AutoGenerateColumns="False" OnRowDataBound="grd_ListNOCApps_RowDataBound" OnPageIndexChanging="grd_ListNOCApps_PageIndexChanging">
                                <EmptyDataRowStyle HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Consignment ID" DataField="CID">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Importer" DataField="IMP">
                                        <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                        <ItemStyle Width="13%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Custom House Agent" DataField="CHA">
                                        <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                        <ItemStyle Width="13%" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="BOE" HeaderText="Bill Of Entry">
                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="BOEDT" HeaderText="BOE Date">
                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PRD" HeaderText="Product" />
                                    <asp:TemplateField HeaderText="NOC/NCC No">
                                        <ItemTemplate>
                                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("NCNO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                        <ItemStyle HorizontalAlign="Center" Width="9%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="NCDT" HeaderText="NOC/NCC Date">
                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="NOC Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Status" runat="server" Text='<%# Bind("NCSTT") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                        <ItemStyle HorizontalAlign="Center" Width="6%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <asp:LinkButton Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma" runat="server"
                                                ID="lnk_NOC" OnClick="lnk_NOC_Click"></asp:LinkButton><br />
                                            <asp:HyperLink runat="server" Font-Bold="true" Font-Size="X-Small" Font-Names="tahoma"
                                                ID="lnk_Report" Target="_blank" Text="View Report" NavigateUrl='<%# Bind("REPORT") %>'></asp:HyperLink>
                                            <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("CID") %>' />
                                            <asp:HiddenField runat="server" ID="hdn_BOE" Value='<%# Bind("BOE") %>' />
                                            <asp:HiddenField runat="server" ID="hdn_Item" Value='<%# Bind("ITEM") %>' />
                                            <asp:HiddenField runat="server" ID="hdn_HS" Value='<%# Bind("HS") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="9%" />
                                        <ItemStyle HorizontalAlign="Center" Width="9%" VerticalAlign="Middle" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                <EditRowStyle HorizontalAlign="Center" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
