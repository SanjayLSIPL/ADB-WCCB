<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="CHAApplicationHistory.aspx.cs" Inherits="CHA_Module_CHAApplicationHistory"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" class="login" style="margin: 0px;">
                    <legend>List of Application(s) - For Approved NOC </legend>
                    <asp:GridView ID="gvProducts" runat="server" CssClass="mGrid1" PagerStyle-CssClass="pgr"
                        AutoGenerateColumns="false" OnDataBound="gvProducts_DataBound" PageSize="10"
                        OnRowDataBound="gvProducts_RowDataBound" Width="100%" OnPageIndexChanging="gvProducts_PageIndexChanging"
                        EmptyDataText="No NOC history available for this Custom House Agent" EmptyDataRowStyle-HorizontalAlign="Center">
                        <Columns>
                            <%--<asp:TemplateField HeaderText="Sr No" ItemStyle-Width="5%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_sr" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="5%"></ItemStyle>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_ConID" runat="server" Text='<%#Bind("App_ID")%>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer" ItemStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblImporter" runat="server" Text='<%#Bind("Importer")%>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="10%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product" ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Prd")%>'></asp:Label>
                                    <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%#Bind("Item")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="15%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Scrutiny Status" ItemStyle-Width="6%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblScrutiny" runat="server" Text='<%#Bind("Status")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="6%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment" ItemStyle-Width="7%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPayment" runat="server" Text="Completed"></asp:Label>
                                    <asp:HiddenField ID="hdnPayment" runat="server" Value='<%#Bind("St")%>' />
                                    <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("App_ID")%>' />
                                    <asp:HiddenField ID="Status" runat="server" Value='<%#Bind("STATUS1")%>' />
                                    <asp:HiddenField ID="SampleRequired" runat="server" Value='<%#Bind("ISR")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="7%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment" ItemStyle-Width="12%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblAppoint" runat="server" Text='<%#Bind("InspOff")%>' Visible="false"></asp:Label>
                                    <asp:HiddenField ID="hdnAppoint" runat="server" Value='<%#Bind("InspOff")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="12%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sampling Details" ItemStyle-Width="40%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblSampleDes" runat="server" Text="N/A" Visible="false"></asp:Label>
                                    <asp:GridView ID="gvSample" runat="server" CssClass="mGrid2" AutoGenerateColumns="false"
                                        OnRowDataBound="gvSample_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sample ID" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSamID" runat="server" Text='<%#Bind("SamID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Forwarded to Lab" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdnSubToLab" runat="server" Value='<%#Bind("S_ID")%>' />
                                                    <asp:Label ID="lblSubmitToLab" runat="server" Text='<%#Bind("Lab")%>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Lab Clearance" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRes" runat="server" Text='<%#Bind("Res")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:Label ID="lblSample" runat="server" Text='<%#Bind("SampleNotReq")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="40%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NOC" ItemStyle-Width="5%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblNOC" runat="server" Text='<%#Bind("NOC")%>' Visible="false"></asp:Label>
                                    <asp:HiddenField ID="hdnNOC" runat="server" Value='<%#Bind("NOC")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="5%"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="5%" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnk_CID" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_CID_Click" Text="View Application"></asp:LinkButton>
                                    <asp:HiddenField ID="hdnAppID1" runat="server" Value='<%#Bind("App_ID")%>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="5%"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle HorizontalAlign="Right" />
                    </asp:GridView>
                    <asp:LinkButton ID="lnk_show_all" Font-Bold="true" CssClass="redlink_mini" Font-Size="X-Small"
                        Font-Names="tahoma" ForeColor="#3B5998" runat="server" OnClick="lnk_show_all_Click"></asp:LinkButton>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
