<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ApptRec.aspx.cs" Inherits="INS_ApptRec" Title="WCCB IMPORT CLEARANCE SYSTEM"
    MaintainScrollPositionOnPostback="true" %>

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

    <script type="text/javascript">
        function GetAlert(cid) {
            var aa = cid;
            var boolVal = confirm('By acknowledging you are confirming that you will be present at the location on the appointment date time. Proceed?');
            if (boolVal == true) {
                return true;
            }
            else {
                return false;
            }
        }

    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) - Forwarded By Authorized Officer</legend>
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
                                                    <td  style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2013020000XXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Bill of Entry
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="TxtBOE" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="TxtBOE" WatermarkText="BOE">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        Appointment From Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtAppntFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtAppntFrmDate"
                                                            PopupButtonID="txtAppntFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtAppntFrmDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Appointment To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtAppntToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtAppntToDate"
                                                            PopupButtonID="txtAppntToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtAppntToDate" WatermarkText="DD/MM/YYYY">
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
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="grd_AppAcknoledgedByAO" runat="server" AutoGenerateColumns="false"
                        AllowPaging="True" EmptyDataText="No application(s) forwarded by authorized officer at this time..!"
                        CssClass="mGrid1" Width="100%" OnPageIndexChanging="grd_AppAcknoledgedByAO_PageIndexChanging"
                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="grd_AppAcknoledgedByAO_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ConsignmentID">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignID" runat="server" Text='<%#Bind("C_ID") %>'></asp:Label>
                                    <asp:HiddenField ID="hdnPort" runat="server" Value='<%#Bind("PortofEntry")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Appointment Date" DataField="appntDt" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:BoundField HeaderText="Appointment Time" DataField="appntTime" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:BoundField HeaderText="Port Name" DataField="portname" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="10%" />
                            <asp:TemplateField HeaderText="CFS Location">
                            <ItemTemplate>
                            <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                             <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Product and Sample Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridSampDtls" Width="100%" runat="server" AutoGenerateColumns="false"
                                        EmptyDataRowStyle-HorizontalAlign="Center" CssClass="mGrid1">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblsrNo" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                <ItemStyle HorizontalAlign="Center" Width="7%" Font-Size="X-Small" />
                                            </asp:TemplateField>
                                             <asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Product" DataField="Description" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Rad. Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                                DataField="NoofRadSamples" ItemStyle-Width="12%" />
                                            <asp:BoundField HeaderText="Normal Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                                DataField="NoofSample" ItemStyle-Width="12%" />
                                            <asp:TemplateField HeaderText="Container ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblContId" runat="server" Text='<%#Bind("ContainerTobeGrounded") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="10%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="49%" />
                             <ItemStyle HorizontalAlign="Center" Width="49%" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Action">
                               <ItemTemplate>
                                    <asp:HiddenField ID="sampleid" runat="server" Value='<%#Bind("Sampleid") %>' />
                                    <asp:LinkButton runat="server" ID="lnk_Process" Text="Acknowledge" OnClick="lnk_Process_Click"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                        OnClientClick="javascript:return GetAlert()"></asp:LinkButton>||
                                    <asp:LinkButton runat="server" ID="lnkViewHistory" Text="View History" OnClick="lnkViewHistory_Click"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClientClick="aspnetForm.target ='_blank';" ></asp:LinkButton>
                                    <asp:Label ID="lblMsg" runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="Red" Font-Bold="True" ></asp:Label>
                                     <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("C_ID")%>' />
                                    <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                <ItemStyle HorizontalAlign="Center" Width="6%" />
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
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsrNo" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" Font-Size="X-Small" />
                                        </asp:TemplateField>
                                         <asp:BoundField HeaderText="BOE" DataField="BillofEntry" ItemStyle-Font-Size="X-Small" />
                                        <asp:BoundField HeaderText="Product" DataField="Description" ItemStyle-Font-Size="X-Small" />
                                        <asp:BoundField HeaderText="Rad. Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                            DataField="NoofRadSamples" ItemStyle-Width="12%" />
                                        <asp:BoundField HeaderText="Normal Sample" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small"
                                            DataField="NoofSample" ItemStyle-Width="12%" />
                                        <asp:TemplateField HeaderText="Container ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblContId" runat="server" Text='<%#Bind("ContainerTobeGrounded") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="10%" />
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
