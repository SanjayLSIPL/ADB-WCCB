<%@ Page Title="WCCB IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="RejectedNOC.aspx.cs" Inherits="Importer_RejectedNOC" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Application(s) For Which NCC Is Generated</legend>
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
                    <asp:GridView ID="gvApplication" PageSize="10" AllowPaging="True" runat="server"
                        AutoGenerateColumns="false" CssClass="mGrid1" EmptyDataText="No application(s) in this bin at this time."
                         OnPageIndexChanging="gvApplication_PageIndexChanging">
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
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer" ItemStyle-Width="9%">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ImpName" runat="server" Text='<%#Bind("IMP")%>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="6%">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbl_NCC" Text="NCC Generated"></asp:Label> &nbsp;&nbsp;||
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("CID")%>' />
                                    <asp:LinkButton ID="lnk_AppView"  runat="server" OnClick="lnk_AppView_Click"
                                        Text="View Application" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                        Font-Bold="True"></asp:LinkButton><br />
                                    <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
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
                                        <asp:GridView ID="gridPrdDtls"  runat="server" CssClass="mGrid1" AutoGenerateColumns="false">
                                         <Columns>
                                         <asp:BoundField DataField="BOE" HeaderText="BOE" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Center"
                                             ItemStyle-HorizontalAlign="Center" />
                                         <asp:BoundField DataField="Prd" HeaderText="Product" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                             ItemStyle-HorizontalAlign="Center" />
                                         <asp:BoundField DataField="InsOff" HeaderText="INSPECTION OFFICER" HeaderStyle-Width="10%"
                                             HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                
                                          <asp:TemplateField HeaderText="Visual Inspection Report">
                                          <ItemTemplate>
                                          <asp:HiddenField ID="hdnDoc" runat="server" Value='<%#Bind("Doc")%>' />
                                          <asp:HyperLink ID="lnkDoc" runat="server" Text="View Inspection Report" Font-Size="X-Small"
                                          Font-Names="tahoma" ForeColor="#3B5998" Target="_blank" Font-Bold="True"></asp:HyperLink>
                                          </ItemTemplate>
                                         <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                         <ItemStyle HorizontalAlign="Center" Width="10%" />
                                         </asp:TemplateField>

                                     <asp:BoundField DataField="SamID" HeaderText="SAMPLE ID" HeaderStyle-Width="20%"
                                         HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                     <asp:BoundField DataField="Res" HeaderText="LAB RESULT" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Center"
                                         ItemStyle-HorizontalAlign="Center" />
                                         <asp:TemplateField HeaderText="ACTION" ItemStyle-Width="15%" Visible="false">
                                             <ItemTemplate>
                                                 <%-- added by mansi--%>
                                                   <asp:LinkButton ID="lnkNOC"  runat="server" Text="View NCC" OnClick="lnkNOC_Click"
                                                     Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" /> <br />
                                                 <%-- Ended by mansi--%>

                                                 <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' />
                                                 <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                 <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("CID")%>' />
                                                 <asp:HiddenField ID="hdnNOCDays" runat="server" Value='<%#Bind("Days")%>' />
                                                 <asp:HiddenField ID="hdn_RetestFlag" runat="server" Value='<%#Bind("Flag")%>' />
                                                 <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("ITEM")%>' />
                                                 <asp:HiddenField ID="hdnSampleID" runat="server" Value='<%#Bind("SamID")%>' />
                                                 <asp:HiddenField ID="hdnCFS" runat="server" Value='<%#Bind("CFS")%>' />
                                                 <asp:HiddenField ID="hdnResult" runat="server" Value='<%#Bind("Res")%>' />
                                                 <asp:LinkButton ID="lnk_ApplyForReTest" runat="server" Text="" OnClick="lnkApplyForReTest_Click"
                                                     Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" />
                                                   <%-- added by mansi--%>
                                                 <br />
                                                  <asp:HyperLink runat="server" ID="lnk_Report" Font-Bold="true" Font-Names="tahoma"
                                                 Font-Size="X-Small" Text="View Lab Report" Target="_blank" ForeColor="#3B5998"></asp:HyperLink>
                                                 <asp:HiddenField ID="hdnReportfile" runat="server" Value='<%#Bind("Report")%>' />
                                                 <asp:HiddenField ID="hdnlabstatus" runat="server" Value='<%#Bind("Res")%>' />
                                                 <%-- Ended by mansi--%>


                                             </ItemTemplate>
                                             <ItemStyle HorizontalAlign="Center" />
                                             <HeaderStyle HorizontalAlign="Center" />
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
