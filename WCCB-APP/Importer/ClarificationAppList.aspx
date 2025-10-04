<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ClarificationAppList.aspx.cs" Inherits="Importer_ClarificationAppList" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) - For Clarification</legend>
                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>
                                <asp:GridView ID="gvApplications" PageSize="10" AllowPaging="True" runat="server" PagerStyle-CssClass="pgr"
                                    AutoGenerateColumns="false" CssClass="mGrid1" EmptyDataText="No Application(s) Found..."
                                    OnPageIndexChanging="gvApplications_PageIndexChanging">
                                    <RowStyle />
                                    <AlternatingRowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Consignment ID" ItemStyle-Width="10%">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_CID" runat="server" Text='<%#Bind("CIDD")%>'></asp:Label>
                                                <asp:HiddenField ID="hdn_CID" runat="server" Value='<%#Bind("CID") %>' />
                                                 <asp:HiddenField ID="hdnItemCode" runat="server" Value='<%#Bind("ItemCode") %>' />
                                                 <asp:HiddenField ID="hdnINVOICE_SR_NO" runat="server" Value='<%#Bind("INVOICE_SR_NO") %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="AO/TO" ItemStyle-Width="12%" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_AOName" runat="server" Text='<%#Bind("AO")%>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <%--Added By Nandan Rai date 29/01/2016 for show PADR or NON PADR--%>
                                        <asp:TemplateField HeaderText="Type">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="Labl_PADR" Text='<%#Bind("PADR") %>' Style="display:none;" />
                                                <asp:Label runat="server" ID="Label1" Text='<%#Bind("PADS") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                      
                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="20%">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" /><br />
                                                <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkProcess_Click" Text="Process"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                                <br />
                                                <asp:LinkButton ID="lnk_AppView" Visible ="false" runat="server" OnClick="lnk_AppView_Click" Text="View Application"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>

         <table width="100%">
                <tr>
                    <td>
                        <div>
                            <asp:UpdatePanel ID="updtPnlModal" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="PanelModal" Height="500px" Width="1000px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                        <div style="text-align: right; width: 1000px;">
                                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                                ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                        </div>
                                        <table width="100%" cellpadding="0" cellspacing="0" id="trApp" runat="server">
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                           <td>
                                        <asp:GridView ID="gridPrdDtls"  runat="server" CssClass="mGrid1" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField DataField="Importer" HeaderText="IMPORTER" HeaderStyle-Width="30%"
                                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="BOE" HeaderText="BOE DATE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="HS" HeaderText="HSCODE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="Prd" HeaderText="PRODUCT" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                     </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                            PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                            BackgroundCssClass="modalBackground" Drag="false">
                        </cc1:ModalPopupExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

        </td>
    </tr>
</table>
</asp:Content>

