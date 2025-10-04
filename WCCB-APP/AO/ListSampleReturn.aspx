<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ListSampleReturn.aspx.cs" Inherits="AO_ListSampleReturn" Title="" %>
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
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Requested Application(s) for second sample collection</legend>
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
                                                        <cc1:textboxwatermarkextender watermarkcssclass="TextWatermarkCss" id="TextBoxWatermarkExtender1"
                                                            runat="server" targetcontrolid="txtConsignmentID" watermarktext="ICA20110600XXXXXX">
                                                        </cc1:textboxwatermarkextender>
                                                    </td>
                                                    <td style="border-width: 1px; width: 25%; color: #000000; border-color: #C0C0C0;
                                                        font-weight: bold; text-align: left; border-style: solid solid solid none; padding-left: 5px;
                                                        font-family: Tahoma; font-size: small;">
                                                        Sample ID
                                                    </td>
                                                    <td style="font-weight: bold; width: 25%; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtSampleID" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:textboxwatermarkextender watermarkcssclass="TextWatermarkCss" id="TextBoxWatermarkExtender4"
                                                            runat="server" targetcontrolid="txtSampleID" watermarktext="Sample ID">
                                                        </cc1:textboxwatermarkextender>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="color: #000000; width: 25%; font-weight: bold; font-size: small; border-style: none solid solid solid;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        IECODE
                                                    </td>
                                                    <td style="font-weight: bold; width: 25%; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtIECODE" runat="server" CssClass="textEntry1" Font-Names="Tahoma"
                                                            Width="170px"></asp:TextBox>
                                                        <cc1:textboxwatermarkextender watermarkcssclass="TextWatermarkCss" id="TextBoxWatermarkExtender2"
                                                            runat="server" targetcontrolid="txtIECODE" watermarktext="0391139XXX">
                                                        </cc1:textboxwatermarkextender>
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
                                                        <cc1:textboxwatermarkextender watermarkcssclass="TextWatermarkCss" id="TextBoxWatermarkExtender3"
                                                            runat="server" targetcontrolid="txtBillofEntry" watermarktext="669XXXX">
                                                        </cc1:textboxwatermarkextender>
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
                        <cc1:collapsiblepanelextender id="cpe" runat="Server" targetcontrolid="panel2" collapsedsize="0"
                            expandedsize="110" collapsed="True" expandcontrolid="panel1" collapsecontrolid="panel1"
                            autocollapse="False" autoexpand="False" textlabelid="Label3" collapsedtext="(Show Details...)"
                            expandedtext="(Hide Details...)" imagecontrolid="Image1" expandedimage="~/Images/Expndmage1.png"
                            collapsedimage="~/Images/Expndmage2.png">
                        </cc1:collapsiblepanelextender>
                    </div>
            
                   <asp:GridView ID="grd_AllNew" CssClass="mGrid1" EmptyDataText="No Application(s) for returns the sample."
        PageSize="10" AllowPaging="True" runat="server" Width="100%" OnRowDataBound="grd_AllNew_RowDataBound"
        AutoGenerateColumns="False" OnPageIndexChanging="grd_AllNew_PageIndexChanging">
        <EmptyDataRowStyle HorizontalAlign="Center" />
        <Columns>
            <asp:TemplateField HeaderText="Consignment ID">
                <ItemTemplate>
                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("AppWithDate") %>'></asp:Label>
                     <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("CID")%>' />
                    
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                <ItemStyle HorizontalAlign="Center" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Exporting Country">
                <ItemTemplate>
                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                <ItemStyle HorizontalAlign="Center" Width="5%" />
            </asp:TemplateField>
            
             <asp:TemplateField HeaderText="Requested By">
                <ItemTemplate>
                   <asp:Label ID="lbl" runat="server" Text='<%# Bind("Requestedby") %>'></asp:Label>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                <ItemStyle HorizontalAlign="Center" Width="10%" />
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Products Details">
                <ItemTemplate>
                    <asp:GridView CssClass="mGrid2" runat="server" ID="grd_Products" Width="100%" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField HeaderText="SampleID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl" runat="server" Text='<%# Bind("SampleID") %>'></asp:Label>
                                    <asp:HiddenField ID="hdnSampleId" runat="server" Value='<%# Bind("SampleID") %>' />
                                    <asp:HiddenField ID="hdnAppIDNeted" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product">
                                <ItemTemplate>
                                    <asp:Label ID="lbl9" runat="server" Text='<%# Bind("PRD") %>'></asp:Label></ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BOE and BOE Date">
                                <ItemTemplate>
                                    <asp:Label ID="lbl1" runat="server" Text='<%# Bind("BOE") %>'></asp:Label></ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer">
                                <ItemTemplate>
                                    <asp:Label ID="lbl2" runat="server" Text='<%# Bind("IMP") %>'></asp:Label></ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NOC Date">
                                <ItemTemplate>
                                    &nbsp;
                                    <asp:Label ID="lbl3" runat="server" Text='<%# Bind("NocDate") %>'></asp:Label></ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" OnClick="lnk_Process_Click" ID="lnk_Process" Text="Process"
                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton><br />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center" Width="70%" />
                <ItemStyle HorizontalAlign="Center" Width="70%" />
            </asp:TemplateField>
        </Columns>
        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
        <EditRowStyle HorizontalAlign="Center" />
    </asp:GridView>
             </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
