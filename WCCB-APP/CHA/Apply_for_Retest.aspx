<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Apply_for_Retest.aspx.cs" Inherits="CHA_Apply_for_Retest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" runat="server" id="tblMain" style="border: solid 1px gray;" align="center">
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset14" class="login">
                    <legend>Commodity Importer Detail(s)</legend>
                    <table width="100%" cellpadding="5px" cellspacing="0" style="padding-left: 5px;">
                        <tr style="height: 25px;">
                            <td align="left" style="border: 1px solid #808080; font-weight: bold; color: #5F5F5F;">
                                &nbsp; Vessel Name
                            </td>
                            <td align="left" style="border-width: 1px; padding-left: 5px; border-color: #808080;
                                width: 25%; border-bottom-style: solid; border-right-style: solid; border-top-style: solid;
                                padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_VesselName"></asp:Label>
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #808080; font-weight: bold; color: #5F5F5F;">
                                &nbsp; CHA Name
                            </td>
                            <td align="left" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #808080; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_ChaName"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px;">
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #5F5F5F; border-left-style: solid;">
                                &nbsp; Importer IE Code
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_IECode"></asp:Label>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #5F5F5F;">
                                &nbsp; Importer Name
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_ImporterName"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px;">
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #5F5F5F; border-left-style: solid;">
                                &nbsp; Application Number
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_AppNo"></asp:Label>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #5F5F5F;">
                                &nbsp; Application Date
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_AppDT"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px;">
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #696969; border-left-style: solid;">
                                &nbsp; Bill of Entry
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_BOE"></asp:Label>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #5F5F5F;">
                                &nbsp; Bill of Entry Date
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label runat="server" ID="lbl_BOEDate"></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 25px;">
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; font-weight: bold; color: #696969; border-left-style: solid;">
                                &nbsp; Import Type
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid; padding-left: 5px;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid;">
                                &nbsp;
                            </td>
                            <td align="left" style="border-width: 1px; border-color: #808080; border-bottom-style: solid;
                                border-right-style: solid;">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                    <table width="100%" cellpadding="5px" cellspacing="0" style="padding-left: 5px;">
                        <tr style="height: 25px;">
                            <td align="left" style="border-right: 1px solid #808080; border-bottom: 1px solid #808080;
                                padding-left: 5px; border-left-color: #808080; border-left-width: 1px; border-top-color: #808080;
                                border-top-width: 1px; border-right-style: solid; border-bottom-style: solid;
                                border-left-style: solid;" colspan="4">
                                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="mGrid1">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Product" DataField="Prd" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="IGM Number" DataField="IGM" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Import Purpose" DataField="Purpose" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Mode" DataField="Mode" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField HeaderText="Consignment Description" DataField="ConsDesc" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Transit Country" DataField="TrnCntry" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr style="height: 25px;">
                            <td align="center" style="border-right: 1px solid #808080; border-bottom: 1px solid #808080;
                                padding-left: 5px; border-left-color: #808080; border-left-width: 1px; border-top-color: #808080;
                                border-top-width: 1px; border-right-style: solid; border-bottom-style: solid;
                                border-left-style: solid;" colspan="1">
                                Remarks
                            </td>
                            <td align="center" style="border-right: 1px solid #808080; border-bottom: 1px solid #808080;
                                padding-left: 5px; border-left-color: #808080; border-left-width: 1px; border-top-color: #808080;
                                border-top-width: 1px;" colspan="3">
                                <asp:TextBox ID="txtRemarks" runat="server" MaxLength="300" TextMode="MultiLine"
                                    Width="400" Height="30"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height: 25px;">
                            <td align="center" style="border-right: 1px solid #808080; border-bottom: 1px solid #808080;
                                padding-left: 5px; border-left-color: #808080; border-left-width: 1px; border-top-color: #808080;
                                border-top-width: 1px; border-right-style: solid; border-bottom-style: solid;
                                border-left-style: solid;" colspan="4">
                                <div align="center" runat="server" id="Div7" visible="false" style="border: 1px solid #FF3399;
                                    height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                                    font-weight: bold; color: #CC0066;">
                                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <asp:Button ID="Btn_Back" runat="server" Text="Go Back" Visible="false" CssClass="button"
                                    Width="60px" OnClick="Btn_Back_Click" />
                                <asp:Button ID="btnReTest" OnClick="btnReTest_Click" runat="server" Text="Apply for Retest"
                                    Width="120px" CssClass="button" />
                                <asp:Button ID="btnCancel" OnClick="btnCancel_Click" runat="server" Text="Cancel"
                                    Width="60px" CssClass="button" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
