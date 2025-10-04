<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="HSCode_Category.aspx.cs" MaintainScrollPositionOnPostback="true" Inherits="Admin_HSCode_Category" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .accordion
        {
            width: 100%;
        }
        .accordionHeader
        {
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #2E4d7B;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
            cursor: pointer;
        }
        .accordionHeaderSelected
        {
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #5078B3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
            cursor: pointer;
        }
        .accordionContent
        {
            border: 1px dashed #2F4F4F;
            border-top: none;
            padding: 5px;
            padding-top: 10px;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td align="center" colspan="2" style="background-color: #E8E8E8; width: 99;">
                        <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS';
                            font-size: small; font-weight: bold" Text="Product(s) Assignment"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                        <b>Product Category</b>&nbsp;
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="750px" AutoPostBack="true"
                            Font-Bold="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <cc1:Accordion ID="Accordion1" CssClass="accordion" HeaderCssClass="accordionHeader"
        HeaderSelectedCssClass="accordionHeaderSelected" ContentCssClass="accordionContent"
        runat="server">
        <Panes>
            <cc1:AccordionPane ID="AccordionPane" runat="server">
                <Header>
                    List of Product(s) Vs Category Assigned</Header>
                <Content>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <table id="tblPDetail" runat="server" width="100%">
                                <tr>
                                    <td>
                                        <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                            Width="100%" EmptyDataText="No Record is Available." EmptyDataRowStyle-HorizontalAlign="Center"
                                            AllowPaging="True" OnPageIndexChanging="GVDetails_PageIndexChanging" OnRowUpdating="GVDetails_RowUpdating"
                                            OnRowCancelingEdit="GVDetails_RowCancelingEdit" OnRowEditing="GVDetails_RowEditing"
                                            OnRowDataBound="GVDetails_RowDataBound">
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
                                                        <asp:Label ID="lblHSCode" runat="server" Text='<%#Bind("HS") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtHSCode" Width="80px" runat="server" Text='<%#Bind("HS") %>' Enabled="false"></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="4%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Product">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Prd") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <%-- <EditItemTemplate>
                                <asp:TextBox ID="txtProduct" Width="400px" runat="server" Text='<%#Bind("Description") %>'></asp:TextBox>
                            </EditItemTemplate>--%>
                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                    <ItemStyle HorizontalAlign="Left" Width="20%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Category" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMainCategory" runat="server" Text='<%#Bind("MCName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <%-- <EditItemTemplate>
                                <asp:TextBox ID="txtProduct" Width="400px" runat="server" Text='<%#Bind("Description") %>'></asp:TextBox>
                            </EditItemTemplate>--%>
                                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                    <ItemStyle HorizontalAlign="Left" Width="12%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sub Category">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCategory" runat="server" Text='<%#Bind("SCName")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <EditItemTemplate>
                                                        <asp:HiddenField ID="hdnCat" runat="server" Value='<%#Bind("SCName") %>' />
                                                        <asp:HiddenField ID="HdnID" runat="server" Value='<%#Bind("SCID") %>' />
                                                        <%-- <asp:Label ID=" lblECategoryValue" runat="server" Visible="false" Text='<%#Eval("CategoryName") %>'>
                                </asp:Label>--%>
                                                        <asp:DropDownList ID="ddlECategory" runat="server" Width="200px" SelectedItem='<%# Bind("SCName") %>'>
                                                        </asp:DropDownList>
                                                        <%--<asp:TextBox ID="txtCategory" runat="server" Text='<%#Bind("CategoryName") %>'></asp:TextBox>--%>
                                                    </EditItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                    <ItemStyle HorizontalAlign="Left" Width="12%" />
                                                </asp:TemplateField>
                                                <asp:CommandField ShowEditButton="True" HeaderText="Action">
                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="5%" Font-Size="X-Small" Font-Names="tahoma"
                                                        ForeColor="#3B5998" Font-Bold="True" />
                                                </asp:CommandField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="Div1" visible="false" style="border: 1px solid #006600;
                                                background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #006400;">
                                                <asp:Label runat="server" ID="lblMsg" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </Content>
            </cc1:AccordionPane>
            <cc1:AccordionPane ID="AccordionPane1" runat="server">
                <Header>
                    Assign Product(s) Against the Selected Product Category</Header>
                <Content>
                    <asp:UpdatePanel ID="UP_Lab" runat="server">
                        <ContentTemplate>
                            <table width="100%">
                                <tr>
                                    <td align="center">
                                        <table width="100%">
                                            <tr>
                                                <td align="center" runat="server" id="TR_Alpha">
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="GVProduct" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                            Width="100%" EmptyDataText="No Detail(s) Available" EmptyDataRowStyle-HorizontalAlign="Center"
                                            AllowPaging="false" OnPageIndexChanging="GVProduct_PageIndexChanging">
                                            <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="4%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Select">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="ChkbxProduct" runat="server" />
                                                        <%-- <asp:CheckBox ID="CheckBox1" runat="server" ToolTip='<%#Bind("") %>' />--%>
                                                        <asp:HiddenField ID="HdnProduct" runat="server" Value='<%#Bind("Description") %>' />
                                                        <asp:HiddenField ID="HdnHSCODE" runat="server" Value='<%#Bind("HSCODE") %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="HS Code" DataField="HSCODE" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px">
                                                    <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Product" DataField="Description" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                    ItemStyle-Height="30px" HeaderStyle-Height="30px">
                                                    <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    <HeaderStyle HorizontalAlign="Center" Width="76%" />
                                                    <ItemStyle HorizontalAlign="Left" Width="76%" />
                                                </asp:BoundField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                                        <br />
                                        <asp:Button ID="btnMark" Text="Mark" runat="server" CssClass="button" Width="100px"
                                            OnClick="btnMark_Click" />
                                        &nbsp;&nbsp<asp:Button ID="btnClear" Text="Clear" runat="server" CssClass="button"
                                            Width="100px" OnClick="btnClear_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                                background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #006400;">
                                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </Content>
            </cc1:AccordionPane>
        </Panes>
    </cc1:Accordion>
    <table id="tblMsg" runat="server" visible="false" width="100%">
        <tr>
            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0"
                align="center">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #006600;
                        background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lblMsg2" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
                <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                    background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                    font-weight: bold; color: #CC0066;">
                    <asp:Label ID="lblAppMsg" runat="server" Width="100%"></asp:Label></div>
            </td>
        </tr>
    </table>
</asp:Content>
