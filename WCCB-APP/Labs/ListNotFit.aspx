<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ListNotFit.aspx.cs" Inherits="Labs_ListNotFit" Title="Sample's Not Fit For Analysis" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) - Not Fit For Analysis</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView ID="GV_Sample" CssClass="mGrid1" runat="server" Width="100%" AllowPaging="true"
                                AutoGenerateColumns="false" EmptyDataText="No records available.." EmptyDataRowStyle-HorizontalAlign="Center" OnPageIndexChanging="GV_Sample_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" Height="20px" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" Height="20px" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Sample ID" DataField="SMPL" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    <asp:BoundField HeaderText="Description" DataField="DESC" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    <asp:BoundField HeaderText="HS Code" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                    <asp:BoundField HeaderText="Dispatch Mode" DataField="MODE" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    <asp:BoundField HeaderText="Dispatch Date" DataField="DSDT" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    <asp:BoundField HeaderText="Sample Receipt Date" DataField="RCDT" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="hyp_Process" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="true" OnClick="LnkProcess_Click" Text="View"></asp:LinkButton>
                                            <asp:HiddenField runat="server" ID="hidSamID" Value='<%#Bind("SMPL") %>' />
                                            <asp:HiddenField runat="server" ID="hidRCDDT" Value='<%#Bind("RCDT") %>' />
                                            <asp:HiddenField runat="server" ID="hidMode" Value='<%#Bind("MODE") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
