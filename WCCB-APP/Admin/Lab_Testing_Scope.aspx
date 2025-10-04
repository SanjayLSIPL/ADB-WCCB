<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Lab_Testing_Scope.aspx.cs" Inherits="Admin_Lab_Testing_Scope" Title="Untitled Page" %>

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
    <asp:ScriptManager ID="scrptMngr" runat="server">
    </asp:ScriptManager>
    <table width="100%">
        <tr>
            <td align="center" colspan="2" style="background-color: #E8E8E8; width: 99;">
                <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS';
                    font-size: small; font-weight: bold" Text="Laboratory Testing Scope"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" valign="top">
                <asp:Label ID="lblLabName" Text="Lab Name :" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;
                <asp:DropDownList runat="server" ID="DDL_Lab" AutoPostBack="true" OnSelectedIndexChanged="DDL_Lab_SelectedIndexChanged">
                </asp:DropDownList>
                <%--<asp:TextBox ID="txtLabName" runat="server" Enabled="false" Width="300px"></asp:TextBox>--%>
            </td>
        </tr>
    </table>
    <cc1:Accordion ID="Accordion1" CssClass="accordion" HeaderCssClass="accordionHeader"
        HeaderSelectedCssClass="accordionHeaderSelected" ContentCssClass="accordionContent"
        runat="server">
        <Panes>
            <cc1:AccordionPane ID="AccordionPane1" runat="server">
                <Header>
                    Scope Of Analysis As Selected By The Laboratory</Header>
                <Content>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0; margin-top: 0;">
                                <tr>
                                    <td style="width: 100%;">
                                        <asp:GridView runat="server" ID="GV_Assigned" AutoGenerateColumns="False" PagerStyle-CssClass="pgr"
                                            PagerStyle-HorizontalAlign="Right" EmptyDataText="No Product(s) Are Available At This Time...!!!"
                                            CssClass="mGrid1" AllowPaging="false" PageSize="15" OnPageIndexChanging="GV_Assigned_PageIndexChanging"
                                            OnRowDataBound="GV_Assigned_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Category Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCat" runat="server" Text='<%#Bind("SCatName") %>'></asp:Label>
                                                        <asp:HiddenField ID="hdnScatID1" runat="server" Value='<%# Bind("SCatID") %>' />
                                                        <asp:HiddenField ID="hdnMcatID1" runat="server" Value='<%# Bind("MCatID") %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="29%" />
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Discipline">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblChemFlag" runat="server" Width="40px"></asp:Label>
                                                        &nbsp;&nbsp;
                                                        <asp:Label ID="lblBioFlag" runat="server" Width="80px"></asp:Label>
                                                        <asp:HiddenField ID="hdnChemFlag" runat="server" Value='<%#Bind("ChemFlag") %>' />
                                                        <asp:HiddenField ID="hdnBioFlag" runat="server" Value='<%#Bind("BioFlag") %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkBtnDelete" OnClick="lnkBtnDelete_Click" Font-Bold="true" Font-Size="X-Small"
                                                            OnClientClick="return confirm('Are you sure you want to delete this record?');"
                                                            Font-Names="tahoma" ForeColor="#3B5998" runat="server" Text="Delete"></asp:LinkButton>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </Content>
            </cc1:AccordionPane>
            <cc1:AccordionPane ID="AccordionPane" runat="server">
                <Header>
                    Scope Of Analysis Management For Various Product Categories By Lab</Header>
                <Content>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0; margin-top: 0;">
                                <tr>
                                    <td style="width: 100%;">
                                        <asp:GridView runat="server" ID="GV_Cat" AutoGenerateColumns="False" PagerStyle-CssClass="pgr"
                                            PagerStyle-HorizontalAlign="Right" EmptyDataText="No Product(s) Are Available At This Time...!!!"
                                            CssClass="mGrid1" AllowPaging="false" OnRowDataBound="GV_Cat_RowDataBound" PageSize="15"
                                            OnPageIndexChanging="GV_Cat_PageIndexChanging">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Check">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkBox" runat="server" ToolTip="Check this box to add this product category in to your lab's scope of analysis." />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Category Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" Text='<%# Bind("SCatName") %>' runat="server"></asp:Label>
                                                        <asp:HiddenField ID="hdnScatID" runat="server" Value='<%# Bind("SCatID") %>' />
                                                        <asp:HiddenField ID="hdnMcatID" runat="server" Value='<%# Bind("MCatID") %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Discipline">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkDisNameChem" runat="server" ToolTip="Check this box if your laboratory is capable of performing chemical analysis for the selected product category." />&nbsp;Chemical&nbsp;&nbsp;&nbsp;
                                                        <asp:CheckBox ID="chkDiscNameBio" runat="server" ToolTip="Check this box if your laboratory is capable of performing biological analysis for the selected product category." />&nbsp;Biological
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkBtnAdd" OnClick="lnkBtnAdd_Click" Font-Bold="true" Font-Size="X-Small"
                                                            Font-Names="tahoma" ForeColor="#3B5998" runat="server" Text="Add"></asp:LinkButton>&nbsp;
                                                        <%--||&nbsp;
                                            <asp:LinkButton ID="lnkBtnDelete" OnClick="lnkBtnDelete_Click" Font-Bold="true" Font-Size="X-Small"
                                                Font-Names="tahoma" ForeColor="#3B5998" runat="server" Text="Delete"></asp:LinkButton>--%>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                                background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #CC0066;">
                                                <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                        <div align="center" style="width: 100%;">
                                            <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                                background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                                font-weight: bold; color: #003300;">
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
</asp:Content>
