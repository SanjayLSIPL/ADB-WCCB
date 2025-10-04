<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="PrintPNOC.aspx.cs" Inherits="INS_PrintPNOC" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
   <%-- <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="pnlContent">--%>
        <%--   <ProgressTemplate>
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
 <%--   </asp:UpdateProgress>--%>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) to be Print P-NOC</legend>
                 <%--   <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>--%>
                            <div style="width: 100%;">
                                <asp:Panel runat="server" ID="panel1">
                                    <div style="font-weight: bold;">
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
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
                                                            <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Consignment ID
                                                            </td>
                                                            <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtSrchAppID" CssClass="textEntry" runat="server" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender1"
                                                                    runat="server" TargetControlID="txtSrchAppID" WatermarkText="ICA2013020000XXXX">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                            <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">&nbsp;Applied By
                                                            </td>
                                                            <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="txtAppliedBy" runat="server" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender2"
                                                                    runat="server" TargetControlID="txtAppliedBy" WatermarkText="Company Name">
                                                                </cc1:TextBoxWatermarkExtender>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: left; padding-left: 5px; border-style: none solid solid solid; border-width: 1px; color: #000000; border-color: #C0C0C0; font-family: Tahoma; font-size: small;">Sample ID
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="TxtSampID" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>
                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextWaterMrkSample"
                                                                    runat="server" TargetControlID="TxtSampID" WatermarkText="Sample ID">
                                                                </cc1:TextBoxWatermarkExtender>

                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px; color: #000000; border-color: #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small;">Bill Of Entry
                                                            </td>
                                                            <td style="text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                                <asp:TextBox ID="TxtBOE" runat="server" Font-Names="Tahoma" Width="170px"></asp:TextBox>

                                                                <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextWaterMrkBOE"
                                                                    runat="server" TargetControlID="TxtBOE" WatermarkText="BOE">
                                                                </cc1:TextBoxWatermarkExtender>

                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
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
                                    ExpandedSize="100" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                                    AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                                    ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                                    CollapsedImage="~/Images/Expndmage2.png">
                                </cc1:CollapsiblePanelExtender>
                            </div>
                        <asp:GridView ID="gvApplication" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                        PagerSettings-Mode="Numeric" runat="server" EmptyDataText="No records found..."
                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvApplication_RowDataBound"
                        OnPageIndexChanging="gvApplication_PageIndexChanging" AllowSorting="True" >
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="AppWithDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("AppDt")%>'></asp:Label>
                                          <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("AppID")%>' /><br />
                                    <asp:HiddenField ID="hdnRowNo" runat="server" Value='<%#Container.DataItemIndex+1 %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Applied By" DataField="CHA" HeaderStyle-Width="8%" ItemStyle-Width="8%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true" SortExpression="CHA" />
                  
                            <asp:TemplateField HeaderText="Details">
                                <ItemTemplate>
                                   <asp:GridView ID="gvProducts" CssClass="mGrid2" runat="server" AutoGenerateColumns="false">
                                        <Columns>
                                  <asp:TemplateField HeaderText="Sample ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true" SortExpression="AppWithDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSampleID" Text='<%#Bind("SampleID")%>'></asp:Label>
                                 
                                    </ItemTemplate>
                                    </asp:TemplateField>

                                            <asp:BoundField HeaderText="IMPORTER" DataField="IMP" ItemStyle-Width="20%" />
                                            <asp:BoundField HeaderText="BOE" DataField="BOE" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="HS CODE" DataField="HSCode" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField HeaderText="Product(s) as per Packing List" DataField="DESC" ItemStyle-Width="40%" />
                                           
                                            <asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkNOC" runat="server" Text="Generate PNOC" Font-Size="X-Small"
                                                        Font-Names="tahoma" Font-Underline="true" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkNOC_Click" />
                                                   <asp:HiddenField ID="hdnConID" runat="server" Value='<%#Bind("AppID")%>' />
                                                    <asp:HiddenField ID="hdnBOE" runat="server"  Value='<%#Bind("BOE")%>' />
                                                    <asp:HiddenField ID="hdnItem" runat="server"  Value='<%#Bind("Item")%>' />
                                                    <asp:HiddenField ID="hdnHS" runat="server"  Value='<%#Bind("HSCode")%>' />
                                                 </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center"/>
                                                <ItemStyle Width="15%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="60%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                   <%--     </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
