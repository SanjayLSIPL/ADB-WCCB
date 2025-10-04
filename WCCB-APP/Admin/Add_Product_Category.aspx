<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Add_Product_Category.aspx.cs" Inherits="Admin_Add_Product_Category"
    Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td>
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>ADD UPDATE PRODUCT CATEGORIES</legend>
                    <asp:GridView ID="GVCategory" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                        PageSize="25" Width="100%" EmptyDataText="No Records(s) Available" EmptyDataRowStyle-HorizontalAlign="Center"
                        AllowPaging="True" OnPageIndexChanging="GVCategory_PageIndexChanging" ShowFooter="true">
                        <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Category">
                                <ItemTemplate>
                                    <asp:Label ID="lblCategory" runat="server" Text='<%#Bind("MCatName")%>'></asp:Label>
                                    <asp:TextBox ID="txt_EditCategory" runat="server" Width="500px" Text='<%# Bind("MCatName") %>'
                                        Visible="false"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ErrorMessage="Enter Category" ControlToValidate="txt_EditCategory" ValidationGroup="CAT"></asp:RequiredFieldValidator>                                          
                                   
                                    <asp:HiddenField ID="MstrCat" runat="server" Value='<%#Bind("MCatID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:HiddenField ID="hdnCat" runat="server" Value='<%#Bind("MCatName") %>' />
                                    <asp:HiddenField ID="MstrCat" runat="server" Value='<%#Bind("MCatID") %>' />
                                    <asp:TextBox ID="txt_AddCategory" runat="server" Width="500px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ErrorMessage="Enter Category" ControlToValidate="txt_AddCategory" ValidationGroup="CATADD"></asp:RequiredFieldValidator>                                          
                                   
                                </FooterTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="80%" />
                                <ItemStyle HorizontalAlign="Left" Width="80%" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="Lnk_edit" Text="EDIT" Font-Bold="True" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Size="X-Small" OnClick="Lnk_edit_Click"></asp:LinkButton>
                                    <asp:LinkButton runat="server" ID="Lnk_Update" ValidationGroup="CAT" Text="UPDATE" Font-Bold="True" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Size="X-Small" OnClick="Lnk_Update_Click" Visible="false"></asp:LinkButton>
                                    &nbsp; &nbsp;
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Button runat="server" ID="btn_Add" Text="ADD" Width="70px" CssClass="button" ValidationGroup="CATADD"
                                        OnClick="btn_Add_Click" />
                                </FooterTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                                <FooterStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
