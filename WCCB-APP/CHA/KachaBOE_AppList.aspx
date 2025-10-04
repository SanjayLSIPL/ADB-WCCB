<%@ Page Language="C#" AutoEventWireup="true" CodeFile="KachaBOE_AppList.aspx.cs" MasterPageFile="~/SiteInner.master" Title="WCCB IMPORT CLEARANCE SYSTEM" Inherits="CHA_KachaBOE_AppList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) - For Kacha BOE</legend>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>
                                <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available At This Time."
                        PageSize="10" AllowPaging="True" runat="server" ID="grd_AllNew" Width="100%"
                        OnRowDataBound="grd_AllNew_RowDataBound" AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <%-- <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="chk_Select" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"
                                HeaderText="Consignment ID" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("AppWithDate") %>'></asp:Label><asp:HiddenField
                                        ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" SortExpression="CHA" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <%--<asp:Label runat="server" ID="lblsr" Text='<%#Bind("CNT" %>'></asp:Label>--%>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="IMPORTER">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOED") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="HS CODE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl2" runat="server" Text='<%# Bind("HS") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DESCRIPTION">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="59%" />
                                <ItemStyle HorizontalAlign="Center" Width="59%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkProcess" OnClick="lnkProcess_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton><br />
<%--                                    <asp:LinkButton runat="server" ID="lnk_deadApp" OnClick="lnk_deadApp_Click" Text="Mark as Inactive."
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        OnClientClick="return confirm('Are you sure to mark this application as dead application?');"></asp:LinkButton>--%>
                                    <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("App_ID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>