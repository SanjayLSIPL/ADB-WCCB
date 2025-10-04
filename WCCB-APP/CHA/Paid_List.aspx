<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master"
    AutoEventWireup="true" CodeFile="Paid_List.aspx.cs" Inherits="CHA_Paid_List" %>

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
    <table width="100%" cellpadding="1" cellspacing="1">
        <tr>
            <td style="height: 25px;">
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>List of Paid Application(s)</legend>
                    <%--<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td>--%>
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
                                                        HSCode
                                                    </td>
                                                    <td style="font-weight: bold; width: 25%; text-align: left; border-style: solid solid solid none;
                                                        border-width: 1px; border-color: #C0C0C0; padding-left: 5px">
                                                        <asp:TextBox ID="txtHsCode" CssClass="textEntry1" runat="server" Width="170px"></asp:TextBox>
                                                        <cc1:textboxwatermarkextender watermarkcssclass="TextWatermarkCss" id="TextBoxWatermarkExtender4"
                                                            runat="server" targetcontrolid="txtHsCode" watermarktext="08081XXX">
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
                    <asp:GridView ID="gvApplications" PageSize="10" AllowPaging="True" runat="server"
                        PagerStyle-CssClass="pgr" AutoGenerateColumns="false" CssClass="mGrid1" EmptyDataText="ZERO APPLICATIONS IN THIS CATEGORY AS OF NOW...!!! "
                        EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvApplications_RowDataBound"
                        OnPageIndexChanging="gvApplications_PageIndexChanging">
                        <RowStyle />
                        <AlternatingRowStyle />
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
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%#Bind("CIDD")%>'></asp:Label>
                                    <asp:HiddenField ID="hdn_CID" runat="server" Value='<%#Bind("CID") %>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%"/>
                                <HeaderStyle HorizontalAlign="Center" Width="10%"/>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gvAppDetails" runat="server" AutoGenerateColumns="false" CssClass="mGrid2">
                                        <Columns>
                                            <asp:BoundField DataField="IMP" HeaderText="IMPORTER" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="BOE" HeaderText="BOE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="HS" HeaderText="HSCODE" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="Prd" HeaderText="PRODUCT" HeaderStyle-Width="30%" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" />
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                  <ItemStyle HorizontalAlign="Center" Width="58%"/>
                                <HeaderStyle HorizontalAlign="Center" Width="58%"/>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PStatus" runat="server" Text='<%#Bind("PaymentStatus")%>'></asp:Label>
                                     <asp:HiddenField ID="hdnPaymentType" runat="server" Value='<%#Bind("PaymentType")%>'/> 
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="7%"/>
                                <HeaderStyle HorizontalAlign="Center" Width="7%"/>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkProcess" runat="server" OnClick="lnkProcess_Click" Text="View Receipt"
                                        Font-Size="X-Small" Font-Names="tahoma" OnClientClick="aspnetForm.target ='_blank';" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                    <br />
                                    <asp:LinkButton ID="lnk_AppView" runat="server" OnClick="lnk_AppView_Click" Text="View Application"
                                        Font-Size="X-Small" Font-Names="tahoma" OnClientClick="aspnetForm.target ='_blank';" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="14%"/>
                                <HeaderStyle HorizontalAlign="Center" Width="14%"/>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                    <%-- </td>
                        </tr>
                    </table>--%>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
