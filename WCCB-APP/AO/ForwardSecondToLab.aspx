<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="ForwardSecondToLab.aspx.cs" Inherits="AO_ForwardSecondToLab" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="~/UserControl/ConsignmentProducts.ascx" TagName="ConsignmentPRD"
    TagPrefix="PRD" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script src="../JS/Validations.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        function fnClickUpdate(sender, e) {
            __doPostBack(sender, e);
        }
    </script>

    <style type="text/css">
        .text
        {
            font-family: Tahoma;
            font-size: small;
            font-weight: bold;
            color: Black;
        }
        .TextWatermarkCss
        {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
        .style1
        {
            width: 50%;
            height: 39px;
        }
         .QuickLinksFlyoutPopup
        {
            background-color: white;
            border: solid 1px silver;
            padding: 0px;
        }
        .list
        {
            font-family: Verdana;
            font-size: 8pt;
            color: Black;
            font-weight: bold;
            text-decoration: none;
            padding: 0px;
        }
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
       
    </style>
    <asp:ScriptManager ID="script" runat="server">
    </asp:ScriptManager>
    <table id="tblMain" runat="server" width="100%" align="center" border="0">
       
       
        
        
        
        
        
    </table>
    <div id="Maunual_Div" runat="server">
        <table id="Table1" width="100%" runat="server">
            <tr id="tr_LabSec" runat="server">
                <td style="width: 100%;">
                    <fieldset runat="server" id="Fieldset9" style="padding-top: 2px; padding-bottom: 2px;
                        padding-left: 2px; padding-right: 2px;">
                        <legend style="margin: 0;">Analysis & Laboratory Selection</legend>
                        <asp:UpdatePanel runat="server" ID="pnl1" UpdateMode="Always">
                            <ContentTemplate>
                            <asp:Label runat="server" ID="TempLab" Visible="false"></asp:Label>
                                <asp:GridView runat="server" ID="grd_Analysis" AutoGenerateColumns="False" CssClass="mGrid1"
                                    OnRowDataBound="grd_Analysis_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sample ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Sam" runat="server" Text='<%# Bind("SAM") %>'></asp:Label>
                                                <asp:HiddenField runat="server" ID="hdn_CID" Value='<%# Bind("CID") %>' />
                                                <%--  <asp:HiddenField runat="server" ID="hdn_Item" Value='<%# Bind("ITEM") %>' />--%>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                            <ItemStyle HorizontalAlign="Center" Width="13%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Product" DataField="PRD">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Mode Of Dispatch">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" Font-Bold="true" ID="drp_Mode">
                                                    <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                                    <%--<asp:ListItem Text="By Hand" Value="1"></asp:ListItem>--%>
                                                    <asp:ListItem Text="By Post" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="By Courrier" Value="3"></asp:ListItem>
                                                    <asp:ListItem Text="FSSAI Representative" Value="4"></asp:ListItem>
                                                    <asp:ListItem Text="Lab Representative" Value="5"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Left" Width="12%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tests">
                                            <ItemTemplate>
                                                <asp:ListBox runat="server" Width="150px" Font-Bold="true" ID="drp_Tests" SelectionMode="Multiple"></asp:ListBox>
                                                
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                            <ItemStyle HorizontalAlign="Center" Width="13%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Lab Name">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" Width="200px" Font-Bold="true" 
                                                    ID="drp_LabName" AutoPostBack="true" 
                                                    onselectedindexchanged="drp_LabName_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="18%" />
                                            <ItemStyle HorizontalAlign="Left" Width="18%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_Lab_Remark" runat="server" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="18%" />
                                            <ItemStyle HorizontalAlign="Left" Width="18%" />
                                        </asp:TemplateField>
                                        
                                    </Columns>
                                </asp:GridView>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER1" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </fieldset>
                </td>
            </tr>
            <tr id="tr_MsgSec" runat="server">
                <td>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 20%;">
                                &nbsp; &nbsp; End Usage Remarks
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 80%;">
                                <asp:TextBox runat="server" ID="txtEndUsesRemarksManu" Width="99%" CssClass="textEntry1"
                                    TextMode="MultiLine" Height="40px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" Enabled="True"
                                    TargetControlID="txtEndUsesRemarksManu" WatermarkCssClass="watermarked" WatermarkText="Please Enter End usage Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 15px">
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid none none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 20%;">
                                &nbsp; &nbsp; Remarks
                            </td>
                            <td class="bold" style="border-style: none solid none none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 80%;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" CssClass="textEntry1" TextMode="MultiLine"
                                    Height="40px"></asp:TextBox>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkTXTCIEMail" runat="server" Enabled="True"
                                    TargetControlID="txt_Remarks" WatermarkCssClass="watermarked" WatermarkText="Please Enter Remarks...">
                                </cc1:TextBoxWatermarkExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                                <asp:Button runat="server" ID="btn_Submit" Text="FORWARD SAMPLES" CssClass="button"
                                    Width="130px" OnClick="btn_Submit_Click" />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="Button1" Width="70px" Text="GO BACK" CssClass="button"
                                    OnClick="btn_Cancel_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    
    
    
</asp:Content>