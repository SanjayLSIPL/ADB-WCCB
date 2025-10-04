<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleReports.aspx.cs" Inherits="AO_SampleReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table id="tblSearch" runat="server" width="100%">
        <tr>
            <td class="bold" style="width: 40%;" align="right">
                Importer&nbsp;<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                    ToolTip="" />
            </td>
            <td style="width: 60%;" align="left">
                &nbsp;
                <asp:TextBox ID="txtImporter" runat="server">            
                </asp:TextBox>
            </td>
        </tr>
        <tr align="center">
            <td class="bold" style="width: 40%;" align="right">
                IECODE&nbsp;<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                    ToolTip="" />
            </td>
            <td style="width: 60%;" align="left">
                &nbsp;
                <asp:TextBox ID="txtIECode" runat="server">            
                </asp:TextBox>
            </td>
        </tr>
        <tr align="center">
            <td class="bold" style="width: 40%; height: 28px;" align="right">
                Exporting Country&nbsp;<asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png"
                    AlternateText="image" ToolTip="" />
            </td>
            <td style="width: 60%; height: 28px;" align="left">
                &nbsp;&nbsp;<asp:DropDownList ID="ddlSourceCountry" runat="server" Width="165px">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <asp:Button ID="btnSearch" Text="Search" Width="100px" CssClass="button" runat="server"
                    ToolTip="" OnClick="btnSearch_Click"></asp:Button>
                &nbsp;&nbsp;&nbsp;<asp:Button ID="btnAll" Text="View All" Width="100px" CssClass="button"
                    runat="server" ToolTip="" OnClick="btnAll_Click"></asp:Button>
            </td>
        </tr>
    </table>
    <table id="tblGV" runat="server" width="100%">
        <tr>
            <td>
                <asp:GridView runat="server" CssClass="mGrid1" ShowFooter="True" AllowPaging="True"
                    PageSize="20" PagerStyle-CssClass="pgr" PagerStyle-HorizontalAlign="Right" Width="100%"
                    AutoGenerateColumns="False" ID="GVReport" EmptyDataText="No Result(s) Found...!!!"
                    OnPageIndexChanging="GVReport_PageIndexChanging">
                    <EmptyDataRowStyle Font-Bold="True" />
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Consignment ID">
                            <ItemTemplate>
                                <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("CONID") %>'>
                                </asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Importer">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Imp" runat="server" Text='<%# Bind("IMP") %>'>
                                </asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Exporting Country">
                            <ItemTemplate>
                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="BOE">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Boe" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="BOE DATE">
                            <ItemTemplate>
                                <asp:Label ID="lbl_BoeDate" runat="server" Text='<%# Bind("BOED") %>'></asp:Label></ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="DESCRIPTION">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Product" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="NOC Status">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Noc" runat="server" Text='<%# Bind("Status") %>'></asp:Label></ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Qty" runat="server" Text='<%# Bind("Qty") %>'></asp:Label></ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                    </Columns>
                    <%--<PagerStyle HorizontalAlign="Right" CssClass="pgr"></PagerStyle>--%>
                </asp:GridView>
            </td>
        </tr>
    </table>
    <%--<table id="" runat="server" width="100%">
        <tr>
            <td align="center">
                <asp:Label ID="" runat="server" ForeColor="Red"></asp:Label>
            </td>
        </tr>
    </table>--%>
    <table id="tblMsg" runat="server" visible="false" width="100%">
        <tr>
            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0"
                align="center">
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="Div2" visible="false" style="border: 1px solid #006600;
                        background-color: #C1FFC1; width: 100%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #006400;">
                        <asp:Label runat="server" ID="lblMsg" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
