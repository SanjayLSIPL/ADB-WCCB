<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="updateVisualInsp.aspx.cs" Inherits="InspectionOfficer_updateVisualInsp"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc2" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="pnlContent">
        <%-- <ProgressTemplate>
            <div id="IMGDIV" align="center" valign="middle" runat="server" style="opacity: 80;
                filter: alpha(opacity=90); position: fixed; left: 0%; top: 0%; visibility: visible;
                vertical-align: middle; border-style: inset; border-color: black; background-color: #c8d1d4;
                height: 100%; width: 100%;">
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <table align="center" valign="middle" border="0">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image1" runat="server" BorderStyle="None" ImageUrl="~/Images/LOAD.gif" /><br />
                        </td>
                    </tr>
                </table>
            </div>
        </ProgressTemplate>--%>
    </asp:UpdateProgress>
     <%--Added by nandan Rai for refresh page date 01/01/2016--%>
     <br /> <table width="100%" cellpadding="0" cellspacing="0" style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
        
        <tr >
            <td style="color: #C52727;  border: 1px solid #C0C0C0; padding-left: 2px; 
                                                                font-family: Tahoma; font-size: smaller; font-weight: bold;" class="auto-style1" colspan="2" >&nbsp;&nbsp;&nbsp;Note: If you are not able to see the desired consignment, please click on 
                 &nbsp;<asp:LinkButton ID="LnkRefresh" runat="server" Text="Refresh Page" OnClick="LnkRefresh_Click" Font-Names="tahoma"
                ForeColor="#3B5998" Font-Size="Small" Font-Underline="true" ToolTip="Refresh Page" Font-Bold="true"></asp:LinkButton>
            </td>
          
        </tr>
       
    </table>
     <%--End nandan rai--%>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) - For Visual Inspection</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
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
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                                    runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2013020000XXXX">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                                text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                                font-size: small;">
                                                                Applied By
                                                            </td>
                                                            <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtAppliedBy" runat="server" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                                    runat="server" TargetControlID="txtappliedBy" WatermarkText="Company Name">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                                border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                                font-size: small;">
                                                                Inspection From Date
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                                border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtInspFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                    onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtInspFrmDate"
                                                                    PopupButtonID="txtInspFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                </cc1:CalendarExtender>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                                    runat="server" TargetControlID="txtInspFrmDate" WatermarkText="DD/MM/YYYY">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                                color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                                font-size: small;">
                                                                Inspection To Date
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                                border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtInspToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                                    onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                                <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                                <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtInspToDate"
                                                                    PopupButtonID="txtInspToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                                </cc1:CalendarExtender>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                                    runat="server" TargetControlID="txtInspToDate" WatermarkText="DD/MM/YYYY">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                                border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                                font-size: small;">
                                                                Sample ID
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                                border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="TxtSampID" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                              <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextWaterMrkSample"
                                                                    runat="server" TargetControlID="TxtSampID" WatermarkText="Sample ID">
                                                                </cc1:TextBoxWatermarkExtender>
                                                             
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                                color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                                font-size: small;">
                                                               Bill Of Entry
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                                border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="TxtBOE" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                                  
                                                                  <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextWaterMrkBOE"
                                                                    runat="server" TargetControlID="TxtBOE" WatermarkText="BOE">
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
                                    ExpandedSize="120" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                                    AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                                    ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                                    CollapsedImage="~/Images/Expndmage2.png">
                                </cc1:CollapsiblePanelExtender>
                            </div>
                            <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="false" AllowPaging="True"
                                EmptyDataText="No application for update visual inspection at this time..." CssClass="mGrid1"
                                Width="100%" PageSize="12" PagerSettings-Mode="Numeric" OnRowDataBound="gvSampleUpdate_RowDataBound"
                                OnPageIndexChanging="gvSampleUpdate_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consignment ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("C_ID") %>'></asp:Label>
                                            <%-- <asp:HiddenField runat="server" ID="hdnHS" Value='<%#Bind("HSCode") %>' />
                                            <asp:HiddenField runat="server" ID="hdnItem" Value='<%#Bind("ItemCode") %>' />--%>
                                            <asp:HiddenField runat="server" ID="hdnAppID" Value='<%#Bind("C_ID") %>' />
                                            <asp:HiddenField runat="server" ID="hdnSender" Value='<%#Bind("UC") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:TemplateField>
                                     <asp:BoundField HeaderText="Port Name" DataField="Portname" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                                    <asp:TemplateField HeaderText="CFS Location">
                                    <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Applicant">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblName" Text='<%#Bind("CHACOMP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Inspection Date">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblINS" Text='<%#Bind("INSDATE") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Details">
                                        <ItemTemplate>
                                            <asp:GridView ID="gvSampleUpdateDetails" runat="server" AutoGenerateColumns="false"
                                                AllowPaging="false" EmptyDataText="No Application(s) Found..." CssClass="mGrid2"
                                                Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Bind("SAMID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DESCRIPTION">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("DESC") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="30%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="HS CODE">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("HS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CONTAINER NOs.">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("BOE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="17%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="17%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="BOE">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("BillofEntry") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="45%" />
                                        <ItemStyle HorizontalAlign="Center" Width="45%" />
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Action">
                                       <ItemTemplate>
                                            <asp:Label ID="lbl" runat="server" Visible="false" Text="Some product(s) are pending."></asp:Label>
                                            <asp:LinkButton ID="lnk_View" runat="server" Font-Size="X-Small" Visible="false" Font-Names="tahoma"
                                                Font-Bold="true" ForeColor="#3B5998" Text="Print Sample ID" OnClick="lnk_View_Click"></asp:LinkButton><br />
                                           
                                            <asp:LinkButton runat="server" ID="lnkProcess" Text="Update Inspection" Font-Size="X-Small"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="true" OnClick="lnkProcess_Click"></asp:LinkButton>
                                             &nbsp;&nbsp;||  <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                            Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle HorizontalAlign="Center" />
                                <RowStyle HorizontalAlign="Center" />
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
                                         <asp:TemplateField HeaderText="Sample ID">
                                             <ItemTemplate>
                                                 <asp:Label runat="server" ID="lblsr" Text='<%#Bind("SAMID") %>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                             <ItemStyle HorizontalAlign="Center" Width="25%" />
                                         </asp:TemplateField>
                                         <asp:TemplateField HeaderText="DESCRIPTION">
                                             <ItemTemplate>
                                                 <asp:Label runat="server" ID="lblID" Text='<%#Bind("DESC") %>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                             <ItemStyle HorizontalAlign="Center" Width="30%" />
                                         </asp:TemplateField>
                                         <asp:TemplateField HeaderText="HS CODE">
                                             <ItemTemplate>
                                                 <asp:Label runat="server" ID="lblID" Text='<%#Bind("HS") %>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                             <ItemStyle HorizontalAlign="Center" Width="12%" />
                                         </asp:TemplateField>
                                         <asp:TemplateField HeaderText="CONTAINER NOs.">
                                             <ItemTemplate>
                                                 <asp:Label runat="server" ID="lblID" Text='<%#Bind("BOE") %>'></asp:Label>
                                             </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="17%" />
                                             <ItemStyle HorizontalAlign="Center" Width="17%" />
                                         </asp:TemplateField>
                                         <asp:TemplateField HeaderText="BOE">
                                             <ItemTemplate>
                                                 <asp:Label runat="server" ID="lblID" Text='<%#Bind("BillofEntry") %>'></asp:Label>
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
