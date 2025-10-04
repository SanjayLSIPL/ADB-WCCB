<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Lab_Para_Category.aspx.cs" Inherits="Admin_Lab_Para_Category" Title="Untitled Page" %>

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
    <table width="100%">
        <tr>
            <td align="center" colspan="2" style="background-color: #E8E8E8; width: 99;">
                <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS';
                    font-size: small; font-weight: bold" Text="Laboratory Parameter Assignment"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" valign="top">
                <b>Product Category</b>&nbsp;&nbsp
                <asp:DropDownList ID="ddlCategory" runat="server" Width="700px" Font-Bold="true"
                    AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                </asp:DropDownList>
            </td>
        </tr>
    </table>
    <cc1:Accordion ID="Accordion1" CssClass="accordion" HeaderCssClass="accordionHeader"
        HeaderSelectedCssClass="accordionHeaderSelected" ContentCssClass="accordionContent"
        runat="server">
        <Panes>
            <cc1:AccordionPane ID="AccordionPane" runat="server">
                <Header>
                    List of Analysis Parameters For The Selected Product Sub Category</Header>
                <Content>
                    <asp:UpdatePanel ID="UP_Lab" runat="server">
                        <ContentTemplate>
                            <table width="100%">
                                <tr>
                                    <td>
                                        <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                                            <legend>List of tests already assigned to the selected category</legend>
                                            <asp:GridView ID="GVDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                                PageSize="15" Width="100%" EmptyDataText="No Detail(s) Available" EmptyDataRowStyle-HorizontalAlign="Center"
                                                AllowPaging="false" OnPageIndexChanging="GVDetails_PageIndexChanging" OnRowUpdating="GVDetails_RowUpdating"
                                                OnRowCancelingEdit="GVDetails_RowCancelingEdit" OnRowEditing="GVDetails_RowEditing"
                                                OnRowDataBound="GVDetails_RowDataBound" OnRowDeleting="GVDetails_RowDeleting">
                                                <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="3%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sub Category Name" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_SCName" runat="server" Text='<%#Bind("SCName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Left" Width="10%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Test Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_STName" runat="server" Text='<%#Bind("STName") %>'></asp:Label>
                                                            <asp:HiddenField ID="hdn_STIDWithname" runat="server" Value='<%#Bind("STID") %>' />
                                                            <asp:HiddenField ID="hdn_SCIDWithname" runat="server" Value='<%#Bind("SCID") %>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Standard Value">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_SV" runat="server" Text='<%#Bind("StndrdVal") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:HiddenField ID="hdn_STName" runat="server" Value='<%#Bind("STName") %>' />
                                                            <asp:HiddenField ID="hdn_STID" runat="server" Value='<%#Bind("STID") %>' />
                                                            <asp:HiddenField ID="hdn_SCID" runat="server" Value='<%#Bind("SCID") %>' />
                                                            <asp:HiddenField ID="hdn_SV" runat="server" Value='<%#Bind("StndrdVal") %>' />
                                                            <asp:TextBox ID="txt_SV" runat="server"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Test Method">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_TM" runat="server" Text='<%#Bind("TMthd") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <EditItemTemplate>
                                                            <asp:HiddenField ID="hdn_TM" runat="server" Value='<%#Bind("TMthd") %>' />
                                                            <asp:TextBox ID="txt_TM" runat="server"></asp:TextBox>
                                                        </EditItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" HeaderText="Action">
                                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" Font-Bold="true" Font-Names="tahoma"
                                                            ForeColor="#3B5998" Font-Size="X-Small" />
                                                    </asp:CommandField>
                                                </Columns>
                                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                            </asp:GridView>
                                        </fieldset>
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
                    List of Analysis Parameters Which Can Be Assigned To Selected Product Sub Category </Header>
                <Content>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <table id="tblPDetail" runat="server" width="100%">
                                <tr>
                                    <td>
                                        <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                                            <legend>List of tests which can be assigned to the selected category</legend>
                                            <table width="100%">
                                                <tr>
                                                    <td align="center" runat="server" id="TR_Alpha">
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:GridView ID="GV_Lab" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                                Width="100%" EmptyDataText="No Test Parameter(s) Available to Assign" EmptyDataRowStyle-HorizontalAlign="Center"
                                                AllowPaging="false" OnPageIndexChanging="GV_Lab_PageIndexChanging">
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
                                                            <asp:CheckBox ID="ChkbxPara" runat="server" />
                                                            <asp:HiddenField ID="HdnTestID" runat="server" Value='<%#Bind("TestID") %>' />
                                                            <asp:HiddenField ID="HdnTestName" runat="server" Value='<%#Bind("TestName") %>' />
                                                            <asp:HiddenField ID="HdnTestCode" runat="server" Value='<%#Bind("TestCode") %>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Parameter Name" DataField="TestName" HeaderStyle-HorizontalAlign="Center"
                                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                                        ItemStyle-Height="30px" HeaderStyle-Height="30px">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                        <HeaderStyle HorizontalAlign="Center" Width="27%" />
                                                        <ItemStyle HorizontalAlign="Left" Width="27%" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="Standard Value">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_StndrdVal" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Test Method">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txt_TstMat" runat="server"></asp:TextBox>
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
                                <tr>
                                    <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                                background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #006400;">
                                                <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                                background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #CC0066;">
                                                <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr align="center">
                                    <td>
                                        &nbsp;
                                        <asp:Button ID="btnMark" Text="Mark" runat="server" CssClass="button" Width="100px"
                                            OnClick="btnMark_Click" />
                                        &nbsp;&nbsp<asp:Button ID="btnClear" Text="Clear" runat="server" CssClass="button"
                                            Width="100px" OnClick="btnClear_Click" />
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
            </td>
        </tr>
    </table>
</asp:Content>
