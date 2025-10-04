<%@ Page Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="ParameterList.aspx.cs" Inherits="AO_ParameterList" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <fieldset>
        <legend>Parameter List</legend>
        <table width="100%">
            <tr>
                <td>
                    <asp:GridView ID="GV_LabPARA" runat="server" Width="100%" AutoGenerateColumns="False"
                        CssClass="mGrid1" PagerStyle-CssClass="pgr">
                        <Columns>
                            <asp:TemplateField HeaderText="Parameter Tested">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PmTest" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lbl_PmTest1" Text='<%#Eval("ParamTested") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FSS/DGCHS Value">
                                <ItemTemplate>
                                    <asp:Label ID="labeEmailid" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lblName" Text='<%#Eval("PFAValue") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Method">
                                <ItemTemplate>
                                    <asp:Label ID="lblMethod" Text='<%#Eval("Method") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="20%" HorizontalAlign="Center" />
                                <ItemStyle Width="20%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Result Value">
                                <ItemTemplate>
                                    <asp:Label ID="label5" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lblCity" Text='<%#Eval("Result") %>' runat="server" Width="60px"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="10%" HorizontalAlign="Center" />
                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                    <asp:Label ID="label4" runat="server" Visible="false">0</asp:Label>
                                    <asp:Label ID="lblDesignamtion" Text='<%#Eval("Remark") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle Width="30%" HorizontalAlign="Center" />
                                <ItemStyle Width="30%" HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <RowStyle Wrap="true" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
