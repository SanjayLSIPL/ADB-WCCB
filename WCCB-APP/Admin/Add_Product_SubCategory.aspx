<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Add_Product_SubCategory.aspx.cs" Inherits="Admin_Add_Product_SubCategory" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
   <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td>
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>ADD UPDATE PRODUCT SUB CATEGORIES</legend>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" RenderMode="Inline">
                    <ContentTemplate>
                    <asp:GridView ID="GVSubCategory" CssClass="mGrid1" runat="server" 
                        AutoGenerateColumns="False" PageSize="100"
                         Width="100%" EmptyDataText="No Records(s) Available" EmptyDataRowStyle-HorizontalAlign="Center"
                        AllowPaging="True"  ShowFooter="True" 
                        onrowdatabound="GVSubCategory_RowDataBound" 
                        onpageindexchanging="GVSubCategory_PageIndexChanging">
<EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>

                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                 <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                 </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                     <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>                           
                            
                            <asp:TemplateField HeaderText="Sub Category">
                                <ItemTemplate>
                                    <asp:Label ID="lblSubCategory" runat="server" Text='<%#Bind("SCatName")%>'></asp:Label>
                                    <asp:TextBox ID="txt_EditSubCategory" Width="100%" runat="server"  Text='<%# Bind("SCatName") %>'
                                        Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ErrorMessage="Enter Sub Category" ControlToValidate="txt_EditSubCategory" ValidationGroup="SUBCAT"></asp:RequiredFieldValidator>                                          
                                   
                                    <asp:HiddenField ID="MstrSubCat" runat="server" Value='<%#Bind("SCatID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                   
                                    <asp:TextBox ID="txt_AddSubCategory" Width="100%" runat="server" ></asp:TextBox>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ErrorMessage="Enter Sub Category" ControlToValidate="txt_AddSubCategory" ValidationGroup="SUBCATNEW"></asp:RequiredFieldValidator>                                          
                                                                         
                                      </FooterTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                <ItemStyle HorizontalAlign="Left" Width="40%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Category">
                                <ItemTemplate>
                                    <asp:Label ID="lblCategory" runat="server" Text='<%#Bind("MCatName")%>'></asp:Label>
                                  
                                    <asp:HiddenField ID="MstrCat" runat="server" Value='<%#Bind("MCatID") %>' />
                                    <asp:DropDownList ID="ddlCategory" runat="server" Visible="false">
                                    </asp:DropDownList>  
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:HiddenField ID="hdnCat" runat="server" Value='<%#Bind("MCatName") %>' />
                                    <asp:HiddenField ID="MstrCat" runat="server" Value='<%#Bind("MCatID") %>' />
                                 
                                   <asp:DropDownList ID="ddl_AddCategory" runat="server" ></asp:DropDownList>
                                  </FooterTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                <ItemStyle HorizontalAlign="Left" Width="40%" />
                            </asp:TemplateField>
                             <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="Lnk_edit" Text="EDIT" Font-Bold="True" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Size="X-Small" OnClick="Lnk_edit_Click"></asp:LinkButton>
                                    <asp:LinkButton ValidationGroup="SUBCAT" runat="server" ID="Lnk_Update" Text="UPDATE" Font-Bold="True" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Size="X-Small" OnClick="Lnk_Update_Click" Visible="false"></asp:LinkButton>
                                    &nbsp; &nbsp;
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Button runat="server" ID="btn_Add" Text="ADD" Width="70px" CssClass="button" ValidationGroup="SUBCATNEW"
                                        OnClick="btn_Add_Click" />
                                </FooterTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                                <FooterStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        
                     <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView> 
                        <asp:Label ID="lbl_msg" runat="server" ForeColor="#3B5998" Font-Size="X-Small" Text="*If Relevant category is not present in the dropdownlist then add it from Product Category Maintenance"></asp:Label>
                               
                    </ContentTemplate>
                    
                </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

