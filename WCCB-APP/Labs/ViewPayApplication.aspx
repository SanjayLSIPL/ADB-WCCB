<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ViewPayApplication.aspx.cs" Inherits="Labs_ViewPayApplication" Title="Payment Application Detail(s)" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table style="margin-top: 20px" width="100%" align="center">
        <tr>
            <td align="center" style="width: 100%; background-color: #3B5998; color: #E5E5E5;
                height: 25px; font-family: Tahoma; font-weight: bold">
                PAYMENT CLAIMED DETAIL(S)
            </td>
        </tr>
    </table>
    <table align="center" width="100%" style="border: 0px solid #808080; margin-top: 15px">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Payment Application Detail(s)</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <table class="imagetable" width="100%">
                                <tr>
                                    <td align="left" style="width: 25%; font-weight: bold">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Forwarded To Authorized Officer
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        &nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lbl_AOName"></asp:Label>
                                    </td>
                                    <td style="width: 25%; font-weight: bold" align="left">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Application ID
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        &nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lbl_AppID"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 25%; font-weight: bold" align="left">
                                        &nbsp;&nbsp;&nbsp;&nbsp;No of Samples
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        &nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lbl_NoSmpl"></asp:Label>
                                    </td>
                                    <td style="width: 25%; font-weight: bold" align="left">
                                        &nbsp;&nbsp;&nbsp;&nbsp;Amount Claimed
                                    </td>
                                    <td style="width: 25%;" align="left">
                                        &nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lbl_Amount"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 25px">
                                    <td colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:GridView ID="grd_ApplicationDetails" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                            EmptyDataText="Record not found.." EmptyDataRowStyle-HorizontalAlign="Center"
                                            OnRowDataBound="grd_ApplicationDetails_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Consignment No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblConID" runat="server" Text='<%#Bind("CONID")%>'></asp:Label>
                                                        <asp:HiddenField ID="hdnConID" runat="server" Value='<%#Bind("CONID")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="15%" Height="20px" />
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Sample ID" DataField="SAMID" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Lab Code No." DataField="LBCD" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Analyis Start date" DataField="ANSDT" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Analysis End Date" DataField="ANEDT" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:TemplateField HeaderText="Result">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_Result" runat="server" Text='<%#Bind("R")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="10%" Height="20px" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td align="center">
                <asp:LinkButton runat="server" ID="lnk_ReturnBack" Text="Return Back" Font-Size="X-Small"
                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_ReturnBack_Click"></asp:LinkButton>
            </td>
        </tr>
    </table>
</asp:Content>
