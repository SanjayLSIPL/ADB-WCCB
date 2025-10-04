<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Admin_Food.aspx.cs" Inherits="Admin_Food" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .mGrid
        {
            font-family: Arial;
            font-size: 12px;
            background-color: #fff;
        }
        .mGrid td
        {
            font-family: Arial;
            font-size: 12px;
            color: #717171;
        }
        .mGrid th
        {
            color: #fff;
            background: #424242 url(grd_head.png) repeat-x top;
            font-family: Arial;
            font-size: 12px;
            font-weight: bold;
        }
        
        .mGrid .pgr
        {
            font-family: Arial;
            font-size: 12px;
            background: #424242 url(grd_pgr.png) repeat-x top;
        }
        .mGrid .pgr table
        {
            margin: 0;
        }
        .mGrid .pgr td
        {
            font-family: Arial;
            font-size: 12px;
            font-weight: bold;
            color: #fff;
        }
        .mGrid .pgr a
        {
            color: #666;
            text-decoration: none;
        }
        .mGrid .pgr a:hover
        {
            color: #000;
            text-decoration: none;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
            <div style="width: 100%">
                <table id="tblfood_admin" runat="server" width="100%">
                    <tr>
                        <td colspan="12">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <b>List of Food Items Risk Catagory Wise</b> <font size="4">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="12">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;<b>Search by HSCode:</b>
                            <asp:TextBox ID="txtSearch_HSCode" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <b>Search by Description:</b>
                            <asp:TextBox ID="txtSearch_Description" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" CausesValidation="False" Text="Search"
                                OnClick="btnSearch_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="12">
                            &nbsp;
                        </td>
                    </tr>
                </table>
                <asp:GridView ID="gvFood" runat="server" Style="width: 100%;" PagerStyle-CssClass="pgr" BorderWidth="2"
                    ShowFooter="true" CssClass="mGrid" AutoGenerateColumns="False" OnRowCancelingEdit="gvFood_RowCancelingEdit"
                    OnRowEditing="gvFood_RowEditing" OnRowUpdating="gvFood_RowUpdating" OnRowDeleting="gvFood_RowDeleting"
                    RowStyle-HorizontalAlign="Center" EditRowStyle-VerticalAlign="Top" OnRowDataBound="gvFood_RowBound"
                    AllowPaging="true" PageSize="20" OnPageIndexChanging="gvFood_OnPageIndexChanged">
                    <AlternatingRowStyle BackColor="#E9E9E9" />
                    <EditRowStyle BackColor="#EFEFEF" />
                    <Columns>
                        <asp:TemplateField HeaderText="S.No">
                            <ItemTemplate>
                                <asp:Label ID="lblS_no" Font-Bold="true" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="HSCode">
                            <ItemTemplate>
                                <asp:Label ID="lblHSCode" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "HSCode") %>'></asp:Label>
                                <asp:Label ID="lblId" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "Id") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblEditId" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "Id") %>'></asp:Label>
                                <asp:TextBox ID="txtEdit_Hscode" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "HSCode") %>'></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvHscode" runat="server" ControlToValidate="txtEdit_Hscode"
                                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Edit" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtFooter_Hscode" runat="server">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtFooter_HSCode" runat="server" ControlToValidate="txtFooter_Hscode"
                                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Footer" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description">
                            <ItemTemplate>
                                <asp:Label ID="lblDescription" ItemStyle-BackColor="#EFEFEF" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Description") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Width="450px"
                                    Height="25px" Text='<%# DataBinder.Eval(Container.DataItem, "Description") %>'></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Edit" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtFooter_Description" runat="server" TextMode="MultiLine" Width="450px"
                                    Height="25px">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvfooter_Description" runat="server" ControlToValidate="txtFooter_Description"
                                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Footer" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Category of Food">
                            <ItemTemplate>
                                <asp:Label ID="lblCategory" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Food_Category") %>'></asp:Label><br />
                                <asp:Label ID="lblCountry" Font-Bold="true" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "Country_Name") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Category_SelectedIndexChanged">
                                </asp:DropDownList>
                                <br />
                                <asp:Label ID="lblEdit_Category" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Food_Category") %>'></asp:Label>
                                <asp:Label ID="lblEdit_Category_Code" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "Food_Category_Id") %>'></asp:Label>
                                <asp:DropDownList ID="ddlCountry" runat="server" Visible="false" CausesValidation="true">
                                </asp:DropDownList>
                                <asp:Label ID="lblEdit_Country" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Country_Name") %>'></asp:Label>
                                <asp:Label ID="lblEdit_Country_Code" runat="server" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "Country_Code") %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:DropDownList ID="ddlFooter_Category" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFooter_Category_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvFooter_Category" runat="server" ControlToValidate="ddlFooter_Category"
                                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Footer" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:DropDownList ID="ddlFooter_Country" runat="server" Visible="false">                                
                                </asp:DropDownList>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnEdit" runat="server" CommandName="Edit" ValidationGroup="Edit"
                                    Text="Edit" ToolTip="To Edit the Food Category"></asp:LinkButton>
                                <asp:LinkButton ID="lbtnDelete" runat="server" CommandName="Delete" Text="Delete" OnClientClick="javascript:return confirm('Do you want to delete this record?');"
                                    ToolTip="To Delete the Food Category"></asp:LinkButton>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbtnUpdate" runat="server" CommandName="Update" ValidationGroup="EditPrev"
                                    CausesValidation="false" Text="Update" ToolTip="To Update the Food Category"></asp:LinkButton>
                                <asp:LinkButton ID="lbtnCancel" runat="server" CommandName="Cancel" CausesValidation="false"
                                    Text="Cancel" ToolTip="Cancel Edit"></asp:LinkButton>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lbtnAdd" ValidationGroup="Footer" runat="server" OnClick="lbtnAdd_InsertRow"
                                    Text="Add" ToolTip="To Add New Food Category"></asp:LinkButton>
                            </FooterTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <br />
                <br />
            </div>
</asp:Content>
