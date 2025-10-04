<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="LabFwdNote.aspx.cs" Inherits="AO_LabFwdNote" Title="" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager runat="server" ID="scrmng">
    </asp:ScriptManager>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
    <link href="../CSS/validationEngine.jquery.css" rel="stylesheet" type="text/css" />

     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>

    <script src="../JS/jquery.validationEngine.js" type="text/javascript"></script>

    <script type="text/javascript" language="JavaScript">
        function printPageContent(printContainer) {
            var DocumentContainer = document.getElementById("ctl00_ContentMainINSIDE_printArea");
            var WindowObject = window.open('', "PrintWindow", "width=1000,height=1200,top=200,left=200,toolbars=no,scrollbars=no,status=no,resizable=no");
            WindowObject.document.writeln(DocumentContainer.innerHTML);

            WindowObject.document.close(); WindowObject.focus();
            WindowObject.print(); WindowObject.close();
        }
    </script>

    <style>
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">SEARCH</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td colspan="2" align="right" style="border: 1px solid #C0C0C0">
                                <table>
                                    <tr>
                                        <td style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold">Laboratory Name:&nbsp;
                                            <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="ddl_lab" Font-Bold="True"
                                                Font-Names="Trebuchet MS" Font-Size="Smaller">
                                            </asp:DropDownList>
                                            &nbsp;From Date &nbsp;
                                            <asp:TextBox runat="server" onkeypress="return false;" ID="txt_frmdate" CssClass="textEntry1"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txt_frmdate"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                                            </cc1:TextBoxWatermarkExtender>
                                            <cc1:CalendarExtender runat="server" ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txt_frmdate">
                                            </cc1:CalendarExtender>
                                            &nbsp;To Date &nbsp;
                                            <asp:TextBox runat="server" onkeypress="return false;" ID="txt_todate" CssClass="textEntry1"></asp:TextBox>
                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_todate"
                                                WatermarkCssClass="TextWatermarkCss" WatermarkText="for example: dd/MM/YYYY">
                                            </cc1:TextBoxWatermarkExtender>
                                            <cc1:CalendarExtender runat="server" ID="CalendarExtender2" Format="dd/MM/yyyy" TargetControlID="txt_todate">
                                            </cc1:CalendarExtender>
                                            &nbsp;<asp:Button ValidationGroup="search" runat="server" ID="btn_search" Width="60px"
                                                Text="Find" CssClass="button" OnClick="btn_search_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <br />
                                <asp:Label runat="server" ID="lblSearchresult" ForeColor="Black" Font-Bold="True"
                                    Font-Names="Tahoma" Font-Size="Smaller"> </asp:Label>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                                    </div>
                                </div>
                                <asp:Panel Visible="false" runat="server" ID="pnl_search">
                                    <asp:LinkButton runat="server" ID="lnk_Print" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" OnClientClick="printPageContent()">Print</asp:LinkButton>
                                    <fieldset style="margin: 0;" runat="server" id="Fieldset2" class="login">
                                        <legend>Search Result</legend>
                                        <div runat="server" id="printArea" style="margin: 0; padding: 0;">
                                            <table width="100%">
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label runat="server" ID="lbl_Name" Font-Bold="True" Font-Names="tahoma" Font-Size="12pt"
                                                            ForeColor="Black"></asp:Label><br />
                                                        <p style="width: 400px;">
                                                            <asp:Label runat="server" ID="lbl_Add" Font-Bold="True" Font-Names="tahoma" Font-Size="7pt"
                                                                ForeColor="Black"></asp:Label>
                                                        </p>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:GridView ID="GV_Sample" CssClass="mGrid1" AutoGenerateColumns="False" runat="server"
                                                            OnRowDataBound="GV_Sample_RowDataBound">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>

								 <asp:BoundField HeaderText="Counsignment ID" DataField="CID" />

                                                                <asp:TemplateField HeaderText="Sample ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAppID" runat="server" Text='<%# Bind("SAM") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>

                                                                <asp:BoundField HeaderText="Country of Origin" DataField="CountryO" />

                                                                <asp:TemplateField HeaderText="Product Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblitem" runat="server" Text='<%# Bind("itemdesc") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Laboratory Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="imp" runat="server" Text='<%# Bind("LAB") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Dispatched Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbldate" runat="server" Text='<%# Bind("DT") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table width="100%" style="font-family: Tahoma; font-size: small; font-weight: bold; color: #000000">
                                                            <tr>
                                                                <td align="left" colspan="2">
                                                                    <br />
                                                                    I confirm the receipt of the above mentioned Samples.
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" width="75%">
                                                                    <br />
                                                                    <br />
                                                                    Place :
                                                                    <asp:Label runat="server" ID="lbl_State" Font-Bold="True" Font-Names="tahoma" Font-Size="7pt"
                                                                        ForeColor="Black"></asp:Label>
                                                                </td>
                                                                <td align="right" width="25%">
                                                                    <br />
                                                                    Signature
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" width="75%">
                                                                    <br />
                                                                    Date :
                                                                </td>
                                                                <td align="right">Name of Lab Represenative
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </fieldset>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
