<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleAckByLab.aspx.cs" Inherits="AO_SampleAckByLab" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <base target="_self" />
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Applications - Under Inspection & Lab Testing  </legend>
                    <div style="width: 100%;">
                        <asp:Panel runat="server" ID="panel1">
                            <div style="font-weight: bold;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td style="color: #E5E5E5; background-color: #3B5998;" align="left">Click Here For Search Options
                                            <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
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
                                            <table id="Table1" runat="server" width="100%" cellpadding="0" cellspacing="0"
                                                style="font-family: Tahoma; font-size: larger; font-weight: bold; margin-top: 15px;">
                                                <tr style="font-weight: bold; text-align: left; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                    <td style="color: #000000; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px; font-family: Tahoma; font-size: small; font-weight: bold;">Consignment ID
                                                    </td>
                                                    <td style="text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtConsignmentID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender5"
                                                            runat="server" TargetControlID="txtConsignmentID" WatermarkText="ICA20110600XXXXXX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <%--<td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold;
                                                        text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma;
                                                        font-size: small;">
                                                        Source Country
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:DropDownList ID="drpSrchSourceCountry" runat="server" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>--%>
                                                    <td style="border-width: 1px; color: #000000; border-color: #C0C0C0; font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px; font-family: Tahoma; font-size: small;">HS Code
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtHSCode" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender6"
                                                            runat="server" TargetControlID="txtHSCode" WatermarkText="010511XX">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Applied By
                                                    </td>
                                                    <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtAppliedBy" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender7"
                                                            runat="server" TargetControlID="txtAppliedBy" WatermarkText="Company Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                    <td style="font-size: small; font-weight: bold; color: #000000; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Inspector Name
                                                    </td>
                                                    <td style="font-weight: bold; color: #000000; font-size: small; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtInspName" CssClass="textEntry1" runat="server" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender8"
                                                            runat="server" TargetControlID="txtInspName" WatermarkText="Inspector Name">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </td>
                                                </tr>
                                     <tr>

                                                        <td style="color: #000000; font-weight: bold; font-size: small; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">Bill of Entry
                                                        </td>
                                                        <td style="font-weight: bold; text-align: left; border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                            <asp:TextBox ID="TxtBOE" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                                Width="170px"></asp:TextBox>
                                                            <cc1:TextBoxWatermarkExtender WatermarkCssClass="TextWatermarkCss" ID="TextBoxWatermarkExtender9"
                                                                runat="server" TargetControlID="TxtBOE" WatermarkText="Bill of Entry">
                                                            </cc1:TextBoxWatermarkExtender>
                                                        </td>
                                                        <td style="font-size: small; font-weight: bold; color: #000000; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px"></td>
                                                        <td style="font-weight: bold; color: #000000; font-size: small; text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0; padding-left: 5px"></td>
                                                </tr>
                                                
                                                <tr>
                                                    <td colspan="4" align="center" style="font-weight: bold; border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                                        <asp:Button ID="Button1" runat="server" Text="Search" CssClass="button" Width="70px"
                                                            OnClick="btnSearch_Click" />
                                                        <asp:Button ID="Button2" runat="server" Text="Show All" CssClass="button" Width="70px"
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
                            ExpandedSize="125" Collapsed="True" ExpandControlID="panel1" CollapseControlID="panel1"
                            AutoCollapse="False" AutoExpand="False" TextLabelID="Label3" CollapsedText="(Show Details...)"
                            ExpandedText="(Hide Details...)" ImageControlID="Image1" ExpandedImage="~/Images/Expndmage1.png"
                            CollapsedImage="~/Images/Expndmage2.png">
                        </cc1:CollapsiblePanelExtender>
                    </div>
                    <asp:GridView ID="GV_Sample" CssClass="mGrid1" AutoGenerateColumns="False" AllowPaging="true"
                        PageSize="10" PagerSettings-Mode="Numeric" runat="server" 
                        EmptyDataText="No Records Found..." OnPageIndexChanging="GV_Sample_PageIndexChanging"
                        AllowSorting="True" OnSorting="GV_Sample_Sorting">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                SortExpression="AppDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("C_ID")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                             
                            <asp:TemplateField HeaderText="Applied By" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                 SortExpression="CHA">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCHA" Text='<%#Bind("CHACOMP")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

          <asp:TemplateField HeaderText="Exporting Country" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                 SortExpression="CHA">
                                <ItemTemplate>
                                   <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Bill Of Entry" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#E5E5E5"
                                 SortExpression="AppDt">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBOE" Text='<%#Bind("BOE")%>'></asp:Label>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Visual Inspection By" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5"  SortExpression="VI">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVI" Text='<%#Bind("InspOfficerName")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Product Descripation" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5"  SortExpression="VI">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDescription" Text='<%#Bind("Description")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="CFS Location" HeaderStyle-Font-Bold="true"
                                HeaderStyle-ForeColor="#E5E5E5"  SortExpression="VI">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCFSLocatiom" Text='<%#Bind("CFSLocation")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkAction" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" Text="View Application" OnClientClick="aspnetForm.target ='_blank';" OnClick="lnkAction_Click"></asp:LinkButton>
                                    
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />

                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr runat="server" id="R_Indicater" visible="false">
            <td align="left" style="color: Black; font-size: x-small; font-weight: bold;">&nbsp;&nbsp;&nbsp;&nbsp;<asp:Image runat="server" ID="Alert1" Height="10px" Width="10px"
                ImageUrl="~/Images/Alert.gif" />
                *Indicates its been more than 5 Days since this sample is pending.
            </td>
        </tr>
    </table>
</asp:Content>
