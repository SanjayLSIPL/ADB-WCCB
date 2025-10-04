<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="NewProductsApprovedRejected.aspx.cs" Inherits="Admin_NewProductsApprovedRejected"
    Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Product(s) - For Apporval</legend>
                    <asp:GridView ID="GV_Approv" CssClass="mGrid1" runat="server" Width="100%" AllowPaging="true"
                        AutoGenerateColumns="false" EmptyDataText="No records available.." EmptyDataRowStyle-HorizontalAlign="Center"
                        PageSize="20" OnPageIndexChanging="GV_Approv_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" Height="20px" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" Height="20px" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="HS Code" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                            <asp:BoundField HeaderText="Description" DataField="PRD" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:BoundField HeaderText="Applicant" DataField="AppliedBy" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:BoundField HeaderText="Applied Date" DataField="AppliedDT" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                            <asp:TemplateField HeaderText="Action" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="hyp_Process" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="true" OnClick="View_Click" Text="View"></asp:LinkButton>
                                    <asp:HiddenField runat="server" ID="hdnHSCode" Value='<%#Bind("HS") %>' />
                                    <asp:HiddenField runat="server" ID="hidSrNo" Value='<%#Bind("SrNo") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
