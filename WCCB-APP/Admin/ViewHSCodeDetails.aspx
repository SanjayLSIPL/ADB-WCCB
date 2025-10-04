<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ViewHSCodeDetails.aspx.cs" Inherits="Admin_ViewHSCodeDetails" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScripMangerView" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdtPnlView" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <div style="text-align:right;">
                        <a href="HscodeEntry.aspx"><u>Click here to Enter HSCode</u></a>
                        </div>
                        <fieldset>
                            <legend>Search HSCode Details</legend>
                            <table width="100%">
                                <tr>
                                    <td style="width: 50%; text-align: right; padding-right: 10px;">
                                        <b>Enter HSCode</b>
                                    </td>
                                    <td style="width: 50%;">
                                        <asp:TextBox ID="txtHSCode" runat="server"></asp:TextBox>&nbsp;
                                        <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" Width="80px"
                                            OnClick="btnSearch_Click" ValidationGroup="VGShcode" />&nbsp;
                                        <asp:Button ID="btnShowAll" CssClass="button" runat="server" Text="Show All" Width="80px"
                                            OnClick="btnShowAll_Click" />
                                        <asp:RequiredFieldValidator ID="ReqHSCode" ForeColor="Red" ValidationGroup="VGShcode"
                                            runat="server" ControlToValidate="txtHSCode" ErrorMessage="Please Enter HSCODE">
                                        </asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </table>
                            <table id="tabHSCodeDesc" align="center" runat="server" visible="false" width="100%;">
                                <tr>
                                    <td style="width: 100%;" align="center">
                                        <asp:Label ID="lblHSCodeDesc" runat="server" Style="color: Red;">
                                        </asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <fieldset>
                            <legend>List of Categorized Product</legend>
                            <%--OnRowCancelingEdit="GVDetails_RowCancelingEdit" OnRowEditing="GVDetails_RowEditing"
                            OnRowDeleting="GVDetails_RowDeleting" OnRowUpdating="GVDetails_RowUpdating"  --%>
                            <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                Width="100%" EmptyDataText="No Records Available." EmptyDataRowStyle-HorizontalAlign="Center"
                                AllowPaging="True" OnPageIndexChanging="GVDetails_PageIndexChanging"                                
                                OnRowDataBound="GVDetails_RowDataBound" PageSize="10">
                                <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                        <ItemStyle HorizontalAlign="Center" Width="3%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="HS Code">
                                        <ItemTemplate>
                                            <asp:Label ID="lblHSCode" runat="server" Text='<%#Bind("HSCode") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Product">
                                        <ItemTemplate>
                                            <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Description") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                        <ItemStyle HorizontalAlign="Left" Width="25%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Country">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnId" runat="server" Value='<%#Bind("UniqId") %>' />
                                            <asp:HiddenField ID="hdnFlag" runat="server" Value='<%#Bind("Active") %>' />
                                            <asp:Label ID="lblMainCategory" runat="server" Text='<%#Bind("Country_Name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Food Category">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCategory" runat="server" Text='<%#Bind("FoodCat")%>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:HiddenField ID="hdnCat" runat="server" Value='<%#Bind("FoodCat") %>' />
                                            <asp:HiddenField ID="HdnFCode" runat="server" Value='<%#Bind("FCode") %>' />
                                            <asp:HiddenField ID="hdnUniqId" runat="server" Value='<%#Bind("UniqId") %>' />
                                            <asp:DropDownList ID="drpFCategory" runat="server" Width="200px">
                                                <asp:ListItem Text="Risk" Value="R" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="Surveillance" Value="S"></asp:ListItem>
                                                <asp:ListItem Text="Compliance" Value="C"></asp:ListItem>
                                            </asp:DropDownList>
                                        </EditItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="Categorized On">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDate" runat="server" Text='<%#Bind("CreatedDate") %>'></asp:Label>
                                    </ItemTemplate>
                                     <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <%--ShowDeleteButton="true"--%>
                                    <%-- <asp:CommandField ShowEditButton="true" EditText="Active"   HeaderText="Action">
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" Font-Size="X-Small" Font-Names="tahoma"
                                            ForeColor="#3B5998" Font-Bold="True" />
                                    </asp:CommandField>--%>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkStatus" runat="server" OnClick="LinkStatus_Click"
                                               Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="True" CausesValidation="false"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
