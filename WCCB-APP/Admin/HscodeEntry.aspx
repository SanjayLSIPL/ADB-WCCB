<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="HscodeEntry.aspx.cs" Inherits="Admin_HscodeEntry" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScripHSCode" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="updtPnlHSCode" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td>
                        <div style="text-align: right;">
                            <a href="ViewHSCodeDetails.aspx"><u>View Categorized HSCode Details</u></a>
                        </div>
                        <fieldset>
                            <legend>Product Categorization</legend>
                            <table width="100%">
                                <tr>
                                    <td style="width: 50%; text-align: right; padding-right: 10px;">
                                        <b>Enter HSCode</b>
                                    </td>
                                    <td style="width: 50%;">
                                        <asp:TextBox ID="txtHSCode" runat="server"></asp:TextBox>&nbsp;
                                        <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" Width="120px"
                                            OnClick="btnSearch_Click" ValidationGroup="VGShcode" />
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
                            <table width="100%" align="center" id="tabFoodCat" runat="server" visible="false">
                                <tr>
                                    <td style="width: 50%; text-align: right; padding-right: 10px;">
                                        <b>Select Food Category</b>
                                    </td>
                                    <td style="width: 50%;">
                                        <asp:RadioButtonList Font-Bold="true" ID="radList" runat="server" RepeatDirection="Horizontal"
                                            AutoPostBack="True" OnSelectedIndexChanged="radList_SelectedIndexChanged">
                                            <asp:ListItem Text="Risk" Value="1" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Surveillance" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Compliance" Value="3"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%" align="center" id="tabCountry" runat="server" visible="false">
                                <tr>
                                    <td style="width: 50%; text-align: right; padding-right: 10px;">
                                        <b>Select Country of Origin</b>
                                    </td>
                                    <td style="width: 50%;">
                                        <asp:ListBox ID="listCountry" runat="server" SelectionMode="Multiple"></asp:ListBox>
                                    </td>
                                </tr>
                            </table>
                            <table width="100%" align="center" id="tabButton" runat="server" visible="false">
                                <tr>
                                    <td align="center">
                                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="button" Width="150px"
                                            OnClick="btnSave_Click" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <table width="100%" id="tabHSCodeHistory" runat="server" visible="false">
                            <tr>
                                <td style="width: 100%;">
                                    <fieldset>
                                        <legend>HSCode History </legend>
                                        <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                            Width="100%" EmptyDataText="No Records Available." EmptyDataRowStyle-HorizontalAlign="Center"
                                            AllowPaging="True" OnPageIndexChanging="GVDetails_PageIndexChanging" PageSize="10">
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
                                                <asp:TemplateField HeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" Text='<%#Bind("Status") %>'></asp:Label>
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
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
