<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="IssuedNOC.aspx.cs" Inherits="Importer_IssuedNOC" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table align="center" width="100%" style="border: 0px solid #808080" cellpadding="0"
        cellspacing="1">
        <tr>
            <td>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;">
                    <legend style="margin: 0;">List of Application(s) For Which PNOC/NOC Is Generated</legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label3" runat="server"></asp:Label>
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
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                    border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <td style="color: #000000; width: 25%; text-align: left; border: 1px solid #C0C0C0;
                                                        padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Consignment ID
                                                    </td>
                                                    <td style="text-align: left; width: 25%; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtConsignmentID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtConsignmentID" WatermarkText="ICA20110600XXXXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; width: 25%; color: #000000; border-color: #C0C0C0;
                                                        font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small;">
                                                        Source Country
                                                    </td>
                                                    <td style="font-weight: bold; width: 25%; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; width: 25%; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        HSCode
                                                    </td>
                                                    <td style="font-weight: bold; width: 25%; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtHsCode" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtHsCode" WatermarkText="08081XXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; width: 25%; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        BillofEntry
                                                    </td>
                                                    <td style="font-weight: bold; width: 25%; color: #000000; font-size: small; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtBillofEntry" CssClass="textEntry1" runat="server" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtBillofEntry" WatermarkText="669XXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" />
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
                            ExpandedSize="110" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label3" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="gvApplication" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                        PageSize="20" PagerSettings-Mode="Numeric" runat="server" OnRowDataBound="gvApplication_RowDataBound"
                        EmptyDataText="No Application(s) Found..." OnPageIndexChanging="gvApplication_PageIndexChanging"
                        Width="100%" PagerStyle-CssClass="pgr" PagerStyle-HorizontalAlign="Right">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Application ID">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("AppWithDt")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIMP" Text='<%#Bind("IMP")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Source Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                    <%--<asp:Label runat="server" ID="lblIMP" Text='<%#Bind("IMP")%>'></asp:Label>--%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                  <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                      Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" />
                                </ItemTemplate>
                                  <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                  <ItemStyle HorizontalAlign="Center" />
                                  </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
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
                                         <asp:GridView ID="gridPrdDtls" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                          EmptyDataText="No Application(s) Found..." OnRowDataBound="gvProducts_RowDataBound">
                                         <Columns>
                                             <%--<asp:BoundField HeaderText="Importer" DataField="Importer" ItemStyle-Width="15%" />--%>
                                             <asp:BoundField HeaderText="Bill of Entry" DataField="BOE" ItemStyle-Width="10%" />
                                             <asp:BoundField HeaderText="Item Desc [HS Code]" DataField="Prd" ItemStyle-Width="15%" />
                                             <asp:BoundField HeaderText="Inspection Officer" DataField="InsOff" ItemStyle-Width="15%" />
                                                       <%--Added by mansi on 24.07.2018--%>
                                                             <asp:TemplateField HeaderText="Visual Inspection Report">
                                                                 <ItemTemplate>
                                                                     <asp:HiddenField ID="hdnDoc" runat="server" Value='<%#Bind("Doc")%>' />
                                                                     <asp:HyperLink ID="lnkDoc" runat="server" Text="View Inspection Report" Font-Size="X-Small"
                                                                         Font-Names="tahoma" ForeColor="Black" Target="_blank" Font-Bold="True" ></asp:HyperLink>
                                                                 </ItemTemplate>
                                                                 <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                 <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                             </asp:TemplateField>

                                             <asp:TemplateField HeaderText="Sampling" Visible="true" >
                                                 <ItemTemplate>
                                                     <asp:GridView ID="gvSample" runat="server" CssClass="mGrid2" AutoGenerateColumns="false" OnRowDataBound="gvSample_RowDataBound" >
                                                         <Columns>
                                                             <asp:BoundField HeaderText="Sample ID" DataField="SamID" HeaderStyle-Width="40%"
                                                                 ItemStyle-Width="40%" />
                                                             <asp:BoundField HeaderText="Lab Clearance" DataField="Res" HeaderStyle-Width="40%"
                                                                 ItemStyle-Width="40%" />
                                                               <%-- added by mansi--%>
                                               <asp:TemplateField HeaderText="Status">
                                                 <ItemTemplate>
                                                 <asp:HyperLink runat="server" ID="lnk_Report" Font-Bold="true" Font-Names="tahoma"
                                                     Font-Size="X-Small" Text="View Report" Target="_blank" ForeColor="#3B5998"></asp:HyperLink>
                                                     <asp:HiddenField ID="hdnReportfile" runat="server" Value='<%#Bind("Report")%>' />
                                                 </ItemTemplate>
                                                 <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="10%" />
                                             </asp:TemplateField>
                                                            <%-- Ended by mansi--%>
                                                         </Columns>
                                                     </asp:GridView>
                                                 </ItemTemplate>
                                                 <HeaderStyle HorizontalAlign="Center" Width="35%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="35%" />
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="NOC Status">
                                                 <ItemTemplate>
                                                     <%-- added by mansi--%>
                                                     <asp:LinkButton Width="100px" ID="lnkPNOC" runat="server" Text="View PNOC || " Visible="false"
                                                         OnClick="lnkPNOC_Click" Font-Size="X-Small" Font-Names="tahoma" ForeColor="Black"
                                                         Font-Bold="True" />
                                                     <%-- Ended by mansi--%>
                                                    <asp:Label runat="server" ID="lbl_NOC" Text="NOC Issued"></asp:Label>
                                                     <asp:LinkButton Width="100px" ID="lnkNOC"  runat="server" Text="View NOC" Visible="false"
                                                         OnClick="lnkNOC_Click" Font-Size="X-Small" Font-Names="tahoma" ForeColor="Black"
                                                         Font-Bold="True" />
                                                     <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' />
                                                     <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                     <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("App_ID")%>' />
                                                     <asp:HiddenField ID="hdnItem1" runat="server" Value='<%#Bind("IT")%>' />
                                                 </ItemTemplate>
                                                 <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="10%" />
                                             </asp:TemplateField>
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
