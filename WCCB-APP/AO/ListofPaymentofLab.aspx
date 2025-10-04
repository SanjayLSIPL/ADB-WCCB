<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ListofPaymentofLab.aspx.cs" Inherits="AO_ListofPaymentofLab" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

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
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table align="center" width="100%" style="border: 0px solid #808080">
                <tr>
                    <td style="width: 100%;">
                        <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                            padding-left: 2px; padding-right: 2px;">
                            <legend style="margin: 0;">List Of Application(s) - By Laboratories for Payment (Sample
                                Tested)</legend>
                            <div style="width: 100%;">
                                <asp:Panel runat="server" ID="panel1">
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
                                </asp:Panel>
                                <asp:Panel runat="server" ID="panel2" Width="100%" HorizontalAlign="center">
                                    <div>
                                        <table width="100%">
                                            <tr>
                                                <td align="left">
                                                    <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                        style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                        <tr>
                                                            <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px;
                                                                font-family: Tahoma; font-size: small; font-weight: bold;">
                                                                Invoice No.
                                                            </td>
                                                            <td style="text-align: left; border-style: solid solid solid none; border-width: 1px;
                                                                border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtInvoiceNo" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="WatermarkExtender1"
                                                                    runat="server" TargetControlID="txtInvoiceNo" WatermarkText="LTP2011060000XXXXXX">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                                text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                                font-size: small;">
                                                                Lab Name
                                                            </td>
                                                            <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                                border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtLabName" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                                    runat="server" TargetControlID="txtLabName" WatermarkText="XYZ Test,Delhi">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid;
                                                                border-width: 1px; border-color: #C0C0C0; font-size: small; color: #000000;">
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
                                    ExpandedSize="80" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                                    AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                                    ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                                    CollapsedImage="~/Images/Expndmage2.png">
                                </cc1:CollapsiblePanelExtender>
                            </div>
                           
                            <asp:GridView ID="gvApplication" CssClass="mGrid2" runat="server" AutoGenerateColumns="false"
                                EmptyDataText="There are no records available.." EmptyDataRowStyle-HorizontalAlign="Center"
                                AllowPaging="True" AllowSorting="True" OnPageIndexChanging="gvApplication_PageIndexChanging"
                                OnSorting="gvApplication_Sorting">
                                <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Invoice No." DataField="AppID" HeaderStyle-Width="20%"
                                        HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20%"  HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="AppID"> 
                                        <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="20%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Lab Name" DataField="Lab" HeaderStyle-Width="20%" ItemStyle-Width="20%"
                                        HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"  HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                        HeaderStyle-Font-Underline="true" SortExpression="Lab">
                                        <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="20%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Amount Claimed" DataField="Sample" HeaderStyle-Width="20%"
                                        ItemStyle-Width="20%" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Center" Width="20%"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkAction" Text="Process" runat="server" Font-Size="X-Small"
                                                Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998" OnClick="lnkAction_Click"></asp:LinkButton>
                                            <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("AppID") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                        <ItemStyle HorizontalAlign="Center" Width="20%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                           
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
