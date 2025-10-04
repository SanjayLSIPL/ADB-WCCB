<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="SampleSubmittoLab.aspx.cs" Inherits="FSSAI_AO_SampleSubmittoLab" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <style type="text/css">
        .TextWatermarkCss {
            color: Gray;
            font-style: italic;
            font-family: Calibri;
        }
    </style>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="pnlContent">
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
    </asp:UpdateProgress>
    <table align="center" width="100%" style="border: 0px solid #808080">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px; padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) to be Submitted to Laboratory</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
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
                            <asp:GridView ID="GV_Sample" runat="server" AutoGenerateColumns="false" AllowPaging="True"
                                EmptyDataText="No samples to be submitted to laboratory.." EmptyDataRowStyle-HorizontalAlign="Center"
                                CssClass="mGrid1" PageSize="12" PagerSettings-Mode="Numeric" Width="100%" OnRowDataBound="GV_Sample_RowDataBound"
                                OnPageIndexChanging="GV_Sample_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consignment ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("AppDt") %>'></asp:Label>
                                            <%-- <asp:HiddenField runat="server" ID="hdnHS" Value='<%#Bind("HSCode") %>' />
                                            <asp:HiddenField runat="server" ID="hdnItem" Value='<%#Bind("Item") %>' />--%>
                                            <asp:HiddenField runat="server" ID="hdnApp" Value='<%#Bind("AppID") %>' />
                                            <asp:HiddenField ID="hdnSender" runat="server" Value='<%#Bind("UC")%>' />
                                            <asp:HiddenField ID="hdnPortID" runat="server" Value='<%#Bind("PortID")%>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                   <asp:BoundField HeaderText="Port Name" DataField="Portname" ItemStyle-HorizontalAlign="Center" />

                                    <asp:TemplateField HeaderText="Applicant">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblName" Text='<%#Bind("CHA") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField HeaderText="Importer" DataField="ComapnyName" />--%>
                                    <%-- <asp:TemplateField HeaderText="Desciption">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lbldesc" Text='<%#Bind("DESC") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                    </asp:TemplateField>--%>
                                    <%-- <asp:TemplateField HeaderText="HS Code">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblHS" Text='<%#Bind("HS") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Sampling Details">
                                        <ItemTemplate>
                                            <asp:GridView ID="GV_SampleDetails" runat="server" AutoGenerateColumns="false" AllowPaging="false"
                                                EmptyDataText="No Application(s) Found..." CssClass="mGrid2" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="HS Code">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblHsCode" Text='<%#Bind("HsCode") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Desciption">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lbldesc" Text='<%#Bind("DESC") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblsr" Text='<%#Bind("SamID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Container Nos.">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblID1" Text='<%#Bind("Container") %>'></asp:Label>
                                                            <asp:HiddenField ID="hdnSID" runat="server" Value='<%#Bind("SamID")%>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="30%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="BOE">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("BillofEntry") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="45%" />
                                        <ItemStyle HorizontalAlign="Center" Width="45%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkProcess" CausesValidation="false" runat="server" Text="Process"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="true"
                                                OnClick="lnkAction_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle HorizontalAlign="Center" />
                                <RowStyle HorizontalAlign="Center" />
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
