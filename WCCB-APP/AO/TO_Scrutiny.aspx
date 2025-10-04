<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="TO_Scrutiny.aspx.cs" Inherits="INS_TO_Scrutiny" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Application(s) for Scrutiny</legend>
                    <%-- <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
                                        </td>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                            <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>
                        <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                            <div>
                                <table width="100%">
                                    <%--<tr valign="top">--%>
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr>
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                       
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                         BOE No.
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtBOES" runat="server" MaxLength="7" onkeypress="return isNumberKey(event);"
                                                            Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" OnClientClick="return Velidate();" />
                                                        <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                                            OnClick="btnViewAll_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                </table>
                            </div>
                        </asp:Panel>
                        <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                            ExpandedSize="90" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available At This Time."
                        PageSize="10" AllowPaging="True" runat="server" ID="grd_AllNew" Width="100%"
                        OnRowDataBound="grd_AllNew_RowDataBound" AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging"
                       >
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"
                                HeaderText="Consignment ID" SortExpression="AppWithDate">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("AppWithDate") %>'></asp:Label><asp:HiddenField
                                        ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" SortExpression="CHA" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true">
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                               
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="AO Remark">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("AO_Remark")%>'></asp:Label>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                                <%--Added By Nandan Rai date 29/01/2016 for show PADR or NON PADR--%>
                             <asp:TemplateField HeaderText="Type">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Labl_PADR" Text='<%#Bind("PADR") %>' Style="display:none;"/>
                                    <asp:Label runat="server" ID="Labl_PADS" Text='<%#Bind("PADS") %>'/>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <%--End Nandan Rai --%>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="IMPORTER">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BOE DATE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOED") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="HS CODE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl2" runat="server" Text='<%# Bind("HS") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DESCRIPTION">
                                                <ItemTemplate>
                                                    &nbsp;
                                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="59%" />
                                <ItemStyle HorizontalAlign="Center" Width="59%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnk_Process" OnClick="lnk_Process_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                     <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("App_ID")%>' />
                                    <%--created by nandan rai (22/07/2015)--%>
                                      <asp:HiddenField ID="Hdncutomeflag" runat="server" Value='<%#Bind("CustomFlag")%>' />
                                     <asp:HiddenField ID="HdnPortID" runat="server" Value='<%#Bind("PortID")%>' />
                                     <asp:HiddenField ID="HdnCFSLocation" runat="server" Value='<%#Bind("CFSLocation")%>' />
                                    <%--end nandan rai--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                   
                   
                    


                     
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

