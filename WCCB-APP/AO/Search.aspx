<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Search.aspx.cs" Inherits="AO_Search" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="2" cellspacing="2" style="margin: 0; margin-top: 0;">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset3" style="padding-top: 0px; padding-bottom: 0px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Search Consignments By</legend>
                    <table cellpadding="0" cellspacing="0" width="100%" style="min-height: 600px;">
                        <tr>
                            <td style="border: 1px solid #C0C0C0; width: 27%; vertical-align: top;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                   <%-- <tr>
                                        <td colspan="2" class="bold" align="center" style="border-color: #F2F2F2; border-style: solid;
                                            border-width: 1px;">
                                            &nbsp;SEARCH CONSIGNMENTS BY
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Consignment ID
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox ToolTip="Enter a Consignment ID to Search For, If You Dont Remember The Whole Consignment ID Just Eneter Last 4 Digits and Hit Search Button." CssClass="textEntry1" MaxLength="20" runat="server" ID="txt_ConID"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Importer IE Code
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox ToolTip="Enter an Import Export Code to Search For Any Consignments Associated With it..!!!" CssClass="textEntry1" MaxLength="10" runat="server" ID="txt_IEC"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Importer Name
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter an Importer's Name to Search For Any Consignments Associated With it..!!!" MaxLength="20" runat="server" ID="txt_IMPName"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;CHA License No
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Custom House Agent's License Number to Search For Any Consignments Associated With it..!!!" MaxLength="20" runat="server" ID="txt_CHALicense"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;CHA Name
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Custom House Agent's Name to Search For Any Consignments Associated With it..!!!" MaxLength="20" runat="server" ID="txt_CHAName"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;BOE Number
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Bill Of Entry Number to Search For Any Consignments Associated With it..!!!" MaxLength="10" runat="server" ID="txt_BOE"></asp:TextBox>
                                        </td>
                                    </tr>
                                   <%-- <tr visible="false">
                                        <td class="bold" visible="false" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;BOE Date
                                        </td>
                                        <td visible="false" style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Bill Of Entry Date to Search For Any Consignments Associated With it..!!!" MaxLength="15" runat="server" ID="txt_BOED"></asp:TextBox>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Exporting Country
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Exporting Country Name to Search For Any Consignments Associated With it..!!!" MaxLength="30" runat="server" ID="txt_Country"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;IGM Number
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter an IGM Number to Search For Any Consignments Associated With it..!!!" MaxLength="20" runat="server" ID="txt_IGM"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;HS Code
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter an HS Code to Search For Any Consignments Associated With it..!!!" MaxLength="8" runat="server" ID="txt_HS"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <%--<tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Scrutiny Status
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter a Scrutiny Status to Search For Any Consignments Associated With it..!!!" MaxLength="10" runat="server" ID="txt_Scrutiny"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr visible="false">
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Scrutinized On
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" MaxLength="15" ToolTip="Enter Scrutiny Date to Search For Any Consignments Associated With it..!!!" runat="server" ID="txt_ScrDate"></asp:TextBox>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;DD Number
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter a DD Number to Search For Any Consignments Associated With it..!!!" MaxLength="10" runat="server" ID="txt_DD"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Inspector Assigned
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Inspection Officer's Name to Search For Any Consignments Associated With it..!!!" MaxLength="30" runat="server" ID="txt_Inspector"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Sample ID
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter Sample ID to Search For Any Consignments Associated With it..!!!" MaxLength="25" runat="server" ID="txt_SampleID"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;Forwarded To Lab
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter a Laboratory Name to Search For Any Consignments Associated With it..!!!" MaxLength="20" runat="server" ID="txt_Lab"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                            border-top-color: #F2F2F2; border-right-color: #F2F2F2; border-bottom-color: #F2F2F2;
                                            border-left-color: #F2F2F2">
                                            &nbsp;NOC Status
                                        </td>
                                        <td style="border-style: none solid solid none; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:TextBox CssClass="textEntry1" ToolTip="Enter an NOC Status to Search For Any Consignments Associated With it..!!!" MaxLength="10" runat="server" ID="txt_NOCSTT"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:Button runat="server" ID="btn_Reset" Width="70px" Text="RESET" 
                                                CssClass="button" onclick="btn_Reset_Click" />&nbsp;
                                        </td>
                                        <td align="left">
                                            &nbsp;
                                            <asp:Button runat="server" ID="btn_Search" Width="70px" Text="SEARCH" CssClass="button"
                                                OnClick="btn_Search_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; vertical-align: top;
                                border-color: #C0C0C0; width: 73%;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                  <%--  <tr>
                                        <td colspan="2" class="bold" align="center" style="border-color: #F2F2F2; border-style: solid;
                                            border-width: 1px;">
                                            &nbsp;SEARCH RESULTS
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td style="border-style: none solid solid solid; border-width: 1px; border-top-color: #F2F2F2;
                                            border-right-color: #F2F2F2; border-bottom-color: #F2F2F2; border-left-color: #F2F2F2">
                                            <asp:Panel runat="server" ID="pnl" ScrollBars="Horizontal" Height="700px" Width="750px">
                                                <asp:GridView runat="server" PageSize="12" EmptyDataText="No Records Matches With Your Query, Please Refine Your Query And Try Again...!!! "
                                                    PagerStyle-HorizontalAlign="Right" ID="grd_Search" AutoGenerateColumns="False"
                                                    AllowPaging="True" CssClass="mGrid1" PagerStyle-CssClass="pgr">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label1" runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="ConsignmentID" DataField="CID">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="HS Code" DataField="HS">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Importer IE Code" DataField="IE">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Importer Name" DataField="IMP" />
                                                        <asp:BoundField HeaderText="CHA License" DataField="CHAL">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="CHA Name" DataField="CHAN" />
                                                        <asp:BoundField HeaderText="BOE No" DataField="BOE">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="BOE Date" DataField="BOED">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Exporting Country" DataField="CNT" />
                                                        <asp:BoundField HeaderText="Scrutiny Date" DataField="STTDT">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Scrutiny Status" DataField="STT">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="DD Number" DataField="DD">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Inspector Assigned" DataField="INSP">
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Sample ID" DataField="SAM">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Lab Name" DataField="LAB" />
                                                        <asp:BoundField HeaderText="NOC Status" DataField="NOCS">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                    </Columns>
                                                    <PagerStyle CssClass="pgr" />
                                                </asp:GridView>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
