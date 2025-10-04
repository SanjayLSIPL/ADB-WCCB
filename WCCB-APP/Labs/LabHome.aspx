<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="LabHome.aspx.cs" Inherits="Labs_LabHome" Title="Samples Forwarded By Authorized Officers" %>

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
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) Forwarded By Authorized Officers</legend>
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
                                                        Sample ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchSampleID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                            runat="server" TargetControlID="txtSrchSampleID" WatermarkText="6090220134DVXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        HSCode
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchHSCode" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                            runat="server" TargetControlID="txtSrchHSCode" WatermarkText="02021xxx">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        Sample Dispatch from Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchDispatchFrmDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtSrchDispatchFrmDate"
                                                            PopupButtonID="txtSrchDispatchFrmDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtSrchDispatchFrmDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Sample Dispatch To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: none solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchDispatchToDate" runat="server" Font-Names="Tahoma" Width="170px"
                                                            onkeypress="return false;" onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtSrchDispatchToDate"
                                                            PopupButtonID="txtSrchDispatchToDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtSrchDispatchToDate" WatermarkText="DD/MM/YYYY">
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
                    <%--<asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                    <asp:GridView ID="gv_Appication" PageSize="20" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                        AllowPaging="true" Width="100%" EmptyDataText="There are no records avalaible.."
                        EmptyDataRowStyle-HorizontalAlign="Center" OnPageIndexChanging="gv_Appication_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample ID">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbl_SampleID" Text='<%#Bind("SMPL")%>'></asp:Label>
                                    <asp:HiddenField runat="server" ID="hid_ConsignmentID" Value='<%#Bind("CONID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
		
                               <asp:BoundField HeaderText="Country of Origin" DataField="CountryO" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />

                            <asp:BoundField HeaderText="Description" DataField="DESC" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                            <asp:BoundField HeaderText="HSCode" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:TemplateField HeaderText="Sample Dispatch Mode">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbl_Mode" Text='<%#Bind("MDTRP")%>'></asp:Label>
                                    <asp:HiddenField runat="server" ID="hid_Mode" Value='<%#Bind("MDTRP")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Sample Dispatch Date" DataField="CRTON" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnItemcode" runat="server" Value='<%# Eval("ItemCode") %>' />
                                      <asp:HiddenField runat="server" ID="hdnSDDt" Value='<%#Bind("CRTON")%>' />
                                    <asp:LinkButton ID="hyp_Process" runat="server" OnClick="lnk_Process_Click" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                    <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
