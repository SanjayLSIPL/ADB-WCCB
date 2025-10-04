<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="List_LabPaymentApproval.aspx.cs" Inherits="Admin_List_LabPaymentApproval"
    Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="font-weight: bold; text-align: center; border: 1px solid #C0C0C0;">
                            Find Application with Sample ID :
                            <asp:TextBox runat="server" ID="txt_ApplicationID" ValidationGroup="gp1"></asp:TextBox>
                            &nbsp;
                            <asp:Button runat="server" ID="btn_Find" ValidationGroup="gp1" Text="Find" Height="21px"
                                CssClass="button" Width="64px" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td colspan="3">
                            <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                                <legend>LIST OF APPLICATION(S) - FOR APPROVAL OF PAYMENT OF LABORATORY</legend>
                                <asp:GridView Width="100%" CssClass="mGrid1" PagerStyle-CssClass="pgr" runat="server"
                                    ID="grd_SampleForPayments" AllowPaging="True" AutoGenerateColumns="False" PageSize="200"
                                    EmptyDataText="No Sample(s) are pending for payment..!" Font-Bold="True" Font-Names="Tahoma"
                                    OnRowCommand="grd_SampleForPayments_RowCommand" OnRowDataBound="grd_SampleForPayments_RowDataBound">
                                    <PagerSettings FirstPageText="First" LastPageText="Last"/>
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                            <ItemStyle HorizontalAlign="Center" Width="4%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Application ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_ConID" runat="server" Text='<%# Bind("AppID") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Lab" HeaderText="Laboratory" />
                                        <asp:TemplateField HeaderText="No. of Sample">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSample" runat="server" Text='<%# Bind("Sample") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Amount Claimed">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPayment" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sample Approved">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSampleApp" runat="server" Text='<%# Bind("SampleApp") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Amount Approved">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmountApp" runat="server" Text='<%# Bind("AmountApp") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkProcess" runat="server" Text="Process" CommandName="Process" 
                                                    Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998" 
                                                    Font-Size="X-Small" onclick="lnkProcess_Click1"></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle Width="100px" HorizontalAlign="Center" />
                                            <ItemStyle Width="100px" HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                </asp:GridView>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td>
                            <asp:HyperLink ID="hypBack" runat="server" Text="Return Home" NavigateUrl="~/Admin/Home.aspx" Font-Bold="true" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:HyperLink>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
