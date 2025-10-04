<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="FICS_Rejection_Details.aspx.cs" Inherits="FICS_Rejection_Details" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
        <style type="text/css">
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>

   <%-- <script src="../JS/Validations.js" type="text/javascript"></script>--%>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0; margin-top: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 0px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Rejected NOC Application(s)</legend>
                    <div style="width: 100%;">
   <%--                     <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">
                                            Click Here For Search Options
                                            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                                        </td>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="right">
                                            <asp:Image ID="Image1" runat="server" Height="20px" Width="21px" AlternateText="(Show Details...)" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>--%>
                     <%--   <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">--%>
                            <div>
                                <table width="100%">
                                    <%--<tr valign="top">--%>
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr>
                                                    <td style="text-align: left; padding-left: 5px; border-style: solid solid none solid;
                                                        border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma;
                                                        font-size: small;">
                                                        Rejection From Date
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid none none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchFDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%-- <asp:Image ID="img_CalFrom" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter From Date." />--%>
                                                        <cc1:CalendarExtender ID="CalFromDate" runat="server" TargetControlID="txtSrchFDate"
                                                            PopupButtonID="txtSrchFDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                            runat="server" TargetControlID="txtSrchFDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid none none; border-width: 1px;
                                                        color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Rejection To Date
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid none none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSrchTDate" runat="server" Font-Names="Tahoma" Width="170px" onkeypress="return false;"
                                                            onPaste="return false"></asp:TextBox>
                                                        <%--<asp:Image ID="img_CalTo" runat="server" ImageUrl="~/Images/cal1.jpg" ToolTip="Please Enter To Date." />--%>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" TargetControlID="txtSrchTDate"
                                                            PopupButtonID="txtSrchTDate" PopupPosition="BottomRight" Format="dd/MM/yyyy">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                            runat="server" TargetControlID="txtSrchTDate" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid;
                                                    border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small; font-weight: bold;">
                                                        Port
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                        border-color: #C0C0C0; padding-left: 5px">
                                                       
                                                     <asp:DropDownList ID="drpPort" Width="174px" runat="server">
                                                       </asp:DropDownList>
                                                    </td>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                       Country of Origin
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                         <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="174px">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        Product
                                                    </td>
                                                    <td style="font-weight: bold; font-size: small; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-color: #C0C0C0; border-width: 1px;
                                                        padding-left: 5px;">
                                                        <asp:TextBox ID="txtPrdName" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender3"
                                                            runat="server" TargetControlID="txtPrdName" WatermarkText="Enter Product">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        HS Code
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left;
                                                        border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                                        padding-left: 5px">
                                                        <asp:TextBox ID="txtHSCode" MaxLength="8" onkeypress="return isNumberKey(event);"
                                                            runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender4"
                                                            runat="server" TargetControlID="txtHSCode" WatermarkText="09070XXX">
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
                        <%--</asp:Panel>--%>
                    <%--    <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                            ExpandedSize="100" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>--%>
                    </div>
                    <asp:GridView runat="server" ID="grd_Reject" AutoGenerateColumns="False" PagerStyle-CssClass="pgr"
                        PagerStyle-HorizontalAlign="Right" EmptyDataText="No Applications Found!!!"
                        CssClass="mGrid1" AllowPaging="True" OnPageIndexChanging="grd_Reject_PageIndexChanging" EnableModelValidation="True">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="Label3" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            
                    <asp:BoundField HeaderText="HS Code" DataField="HSCode">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Product" DataField="ItemDesc">
                                   <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                              <asp:BoundField HeaderText="Country of Origin" DataField="CNT">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
          <%--                        <asp:TemplateField HeaderText="Country of Origin">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>--%>
                            
                            <asp:BoundField HeaderText="Date of Rejection" DataField="REJDT">
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>

                            <asp:BoundField HeaderText="Reason for Rejection" DataField="Remark">
                                <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

