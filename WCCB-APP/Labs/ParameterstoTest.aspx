<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ParameterstoTest.aspx.cs" Inherits="Labs_ParameterstoTest" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" class="login" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend>Parameter(s) List to be Perform For This Product.</legend>
                    <asp:GridView ID="gv_ADDPARA" runat="server" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" PagerStyle-CssClass="pgr" EmptyDataText ="No Records Found." EmptyDataRowStyle-HorizontalAlign ="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSR1" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Parameter Tested">
                                <ItemTemplate>
                                    <asp:Label ID="lblAddParam" Text='<%#Eval("TEST") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="30%" HorizontalAlign="Center" />
                                <ItemStyle Width="30%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PFA Value">
                                <ItemTemplate>
                                    <asp:Label ID="lblAddPFAValue" Text='<%#Eval("PFA") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="35%" HorizontalAlign="Center" />
                                <ItemStyle Width="35%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Method">
                                <ItemTemplate>
                                    <asp:Label ID="lblMethod" Text='<%#Eval("METHOD") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="30%" HorizontalAlign="Center" />
                                <ItemStyle Width="30%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
