<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="SW_BELOG.aspx.cs" Inherits="AO_SW_ItemApprove_Reject" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
     <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
       <asp:ScriptManager ID="SM" runat="server">
    </asp:ScriptManager>
    <table align="center" width="100%" style="border: 0px solid #808080">
 
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List Of Accepted BOE from Customs</legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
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
                                    <%--<tr valign="top">--%>
                                    <tr>
                                        <td align="left">
                                            <table id="TB_Search" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                             <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Bill of Entry
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="TxtBOE" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                            runat="server" TargetControlID="TxtBOE" WatermarkText="Bill of Entry">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px"> </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                     
                                                    </td>
                                                </tr>
                                                      <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: solid solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Accepted From Date
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                      <asp:TextBox ID="txtAccptFrmDt" runat="server" Font-Names="Tahoma" onkeypress="return false;" onPaste="return false" Width="170px"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalToDate" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtAccptFrmDt" PopupPosition="BottomLeft" TargetControlID="txtAccptFrmDt">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAccptFrmDt" WatermarkCssClass="TextWatermarkCss" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Accepted To Date </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                         <asp:TextBox ID="txtAccptToDt" runat="server" Font-Names="Tahoma" onkeypress="return false;" onPaste="return false" Width="170px"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Format="dd/MM/yyyy" PopupButtonID="txtAccptToDt" PopupPosition="BottomLeft" TargetControlID="txtAccptToDt">
                                                        </cc1:CalendarExtender>
                                                        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtAccptToDt" WatermarkCssClass="TextWatermarkCss" WatermarkText="DD/MM/YYYY">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" />
                                                        <asp:Button ID="btnViewAll" runat="server" Text="Show All" CssClass="button" Width="70px"
                                                          OnClick="btnViewAll_Click"/>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>
                        <cc1:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="panel2" CollapsedSize="0"
                            ExpandedSize="150" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label1" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="gvApplication" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                        PagerSettings-Mode="Numeric" runat="server" EmptyDataText="No records found..."
                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvApplication_RowDataBound"
                        OnPageIndexChanging="gvApplication_PageIndexChanging" AllowSorting="True" PageSize="10">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
 <asp:BoundField HeaderText="Location" DataField="CHA_Code" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"/>

                            <asp:TemplateField HeaderText="Bill Of Entry" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBOE" Text='<%#Bind("BOE")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' /><br />
                                    <asp:HiddenField ID="hdnRowNo" runat="server" Value='<%#Container.DataItemIndex+1 %>' />
                                    <asp:HiddenField ID="hdnUniqueID1" runat="server" Value='<%#Bind("UniqueID")%>' />



                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        
                            <asp:BoundField HeaderText="BOE Date" DataField="BOEDT" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"/>
                             <asp:BoundField HeaderText=" Received On WCCB ICS" DataField="Createdon" HeaderStyle-Width="10%" ItemStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5" HeaderStyle-Font-Underline="true"/>
                            
                            <asp:TemplateField HeaderText="Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gvProducts" CssClass="mGrid2" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvProducts_RowDataBound">
                                        <Columns>
                                   <asp:TemplateField HeaderText="HSCODE" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                HeaderStyle-Font-Underline="true">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhSCode" Text='<%#Bind("HS")%>'></asp:Label>

                                 </ItemTemplate>
                                    </asp:TemplateField>
                                   
                                            <asp:BoundField HeaderText="Item Desc" DataField="ITEM_DESC" />
                                       
                                            <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
<%--                                                    <asp:LinkButton ID="lnkNOC" runat="server" Text="Approve" Font-Size="X-Small"
                                                        Font-Names="tahoma" Font-Underline="true" ForeColor="#3B5998" Font-Bold="True" />--%>
                                                    <asp:Label runat="server" ID="lblRejItem"  Font-Bold="True" ></asp:Label>
                                                     <asp:HiddenField ID="hdnApproved" runat="server" Value='<%#Bind("ApprovedbyAO")%>' />
                                                    <%--<asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' />
                                                    <asp:HiddenField ID="hdnBOEDate" runat="server" Value='<%#Bind("BOE_Date")%>' />
                                                    <asp:HiddenField ID="hdnItem" runat="server"  Value='<%#Bind("ITEM_NO")%>' />
                                                    <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                    <asp:HiddenField ID="hdnUniqueID" runat="server" Value='<%#Bind("UniqueID")%>' />
                                                    <asp:HiddenField ID="hdnInvNo" runat="server" Value='<%#Bind("INVOICE_SR_NO")%>' />
                                                   
                                                    <asp:HiddenField ID="hdnFileName" runat="server" Value='<%#Bind("FileName")%>' />
                                                    <asp:HiddenField ID="hdnHeader" runat="server" Value='<%#Bind("Header")%>' />
                                                     <asp:HiddenField ID="hdnFooter" runat="server" Value='<%#Bind("Footer")%>' />
                                                     <asp:HiddenField ID="hdnCHCode" runat="server" Value='<%#Bind("CHCode")%>' />--%>
                                               </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                 <ItemStyle HorizontalAlign="Center" />
                                                <ItemStyle Width="20%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="60%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                             <asp:BoundField HeaderText="Accepted On" DataField="ApprovedOn" />
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

