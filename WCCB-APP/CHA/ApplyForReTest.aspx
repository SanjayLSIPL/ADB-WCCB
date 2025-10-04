<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ApplyForReTest.aspx.cs" Inherits="CHA_Module_ApplyForReTest" Title ="FOOD IMPORT CLEARANCE SYSTEM" %>
    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="5" cellspacing="5">
        <tr>
            <td>
                <table width="100%" runat="server" id="tblMain" style="border: solid 1px gray;" align="center">
                    <tr>
                        <td align="center" style="height: 25px;" >
                            <center>
                                <legend>Apply for Re-Test</legend>
                            </center>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Panel runat="server" ID="Panel13">
                                <fieldset runat="server" id="Fieldset14" class="login">
                                    <legend>Commodity Importer Detail(s)</legend>
                                    <table width="100%">
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-width: 1px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                                Vessel Name
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                <asp:Label runat="server" ID="Label1"></asp:Label>
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px;
                                                border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                CHA Name
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid;">
                                                <asp:Label runat="server" ID="Label2"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-width: 1px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                                Importer IE Code
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                <asp:Label runat="server" ID="Label3"></asp:Label>
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px;
                                                border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                Importer Name
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid;">
                                                <asp:Label runat="server" ID="Label4"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-width: 1px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                                Application Number
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                <asp:Label runat="server" ID="Label5"></asp:Label>
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px;
                                                border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                Application Date
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid;">
                                                <asp:Label runat="server" ID="Label6"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-width: 1px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                                Bill of Entry
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                <asp:Label runat="server" ID="Label7"></asp:Label>
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px;
                                                border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                Bill of Entry Date
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid;">
                                                <asp:Label runat="server" ID="Label8"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-width: 1px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid; padding-left: 5px;">
                                                Import Type
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                <asp:Label ID="Label9" runat="server"></asp:Label>
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px;
                                                border-color: #a1d1ea; width: 25%; border-bottom-style: solid; border-right-style: solid;">
                                                &nbsp;
                                            </td>
                                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #a1d1ea;
                                                width: 25%; border-bottom-style: solid;">
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-right: 1px solid #a1d1ea; border-bottom: 1px solid #a1d1ea;
                                                padding-left: 5px; border-left-color: #a1d1ea; border-left-width: 1px; border-top-color: #a1d1ea;
                                                border-top-width: 1px;" colspan="4">
                                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="mGrid2"
                                                    Width="100%">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Product" DataField="Prd" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField HeaderText="Mode" DataField="Mode" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField HeaderText="Consignment Description" DataField="ConsDesc" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField HeaderText="Exporting Country" DataField="SrcCntry" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="left" style="border-right: 1px solid #a1d1ea; border-bottom: 1px solid #a1d1ea;
                                                padding-left: 5px; border-left-color: #a1d1ea; border-left-width: 1px; border-top-color: #a1d1ea;
                                                border-top-width: 1px;" colspan="1" class="labelDisplay">
                                                Remarks
                                            </td>
                                            <td align="left" style="border-right: 1px solid #a1d1ea; border-bottom: 1px solid #a1d1ea;
                                                padding-left: 5px; border-left-color: #a1d1ea; border-left-width: 1px; border-top-color: #a1d1ea;
                                                border-top-width: 1px;" colspan="3">
                                                <asp:TextBox ID="TextBox1" runat="server" MaxLength="300" TextMode="MultiLine" Width="400"
                                                    Height="30"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4" align="center">
                                                <div align="center" runat="server" id="Div7" visible="false" style="border: 1px solid #FF3399;
                                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                                    font-weight: bold; color: #CC0066;">
                                                    <asp:Label ID="Label10" runat="server" ForeColor="Red"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr style="height: 25px;">
                                            <td align="center" style="border-right: 1px solid #a1d1ea; border-bottom: 1px solid #a1d1ea;
                                                padding-left: 5px; border-left-color: #a1d1ea; border-left-width: 1px; border-top-color: #a1d1ea;
                                                border-top-width: 1px;" colspan="4">
                                                <asp:Button ID="Button1" OnClick="btnReTest_Click" runat="server" Text="Apply for Retest" CssClass="button" />
                                                <asp:Button ID="Button2" OnClick="btnCancel_Click" runat="server" Text="Cancel" CssClass="button" />
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
                <table id="tblMsg" runat="server" visible="false" width="100%">
                    <tr>
                        <td align="center" style="height: 25px;">
                            Apply for Re-Test
                        </td>
                    </tr>
                    <tr id="trRej" runat="server">
                        <td align="center">
                            <table>
                                <tr>
                                    <td>
                                        <span style="font-size: 11pt"><em>Application has been submitted successfully for re-testing.</em></span>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
