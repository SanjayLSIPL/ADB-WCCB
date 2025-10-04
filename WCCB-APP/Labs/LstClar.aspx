<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="LstClar.aspx.cs" Inherits="Labs_LstClar" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <table align="center" id="tbl_Main" runat="server" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) Sent for Clarification</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:GridView ID="gvLabClarification" PageSize="20" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                            AllowPaging="true" Width="100%" EmptyDataText="There are no records avalaible.."
                                            EmptyDataRowStyle-HorizontalAlign="Center" OnRowDataBound="gvLabClarification_RowDataBound"
                                            OnPageIndexChanging="gvLabClarification_PageIndexChanging">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sample ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbl_SampleID" Text='<%#Bind("SMPL")%>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="13%" />
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Description" DataField="DESC" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="22%" ItemStyle-Width="22%" />
                                                <asp:BoundField HeaderText="HSCode" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="Sample Receipt Date" DataField="SMPLRDT" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                <asp:BoundField HeaderText="AO/TO Remark" DataField="RmrkByAO" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                               <%-- <asp:TemplateField HeaderText="Zone*">
                                                    <ItemTemplate>
                                                        <asp:Image runat="server" ToolTip="Indicates its been more than 10 Days since this sample is pending"
                                                            ID="AlertRed" Height="16px" Width="16px" ImageUrl="~/Images/Alert.gif" />
                                                        <asp:HiddenField runat="server" ID="hid_Diff" Value='<%#Bind("DIFF") %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="hyp_Process" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                            Font-Bold="True" OnClick="lnkResultUpdate_Click" runat="server" Text="Process"></asp:LinkButton><br>
                                                      <%--  <asp:LinkButton ID="lnkViewPrm" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                            Font-Bold="True" OnClick="lnkViewPrm_Click" runat="server" Text="Parameter(s) to be Test"></asp:LinkButton>--%>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                               <%-- <tr runat="server" id="R_Indicater" visible="false">
                                    <td align="left" style="color: Black; font-size: x-small; font-weight: bold;">
                                        &nbsp;&nbsp;&nbsp;&nbsp;<asp:Image runat="server" ID="Alert1" Height="10px" Width="10px"
                                            ImageUrl="~/Images/Alert.gif" />
                                        *Indicates its been more than 10 Days since this sample is pending.
                                    </td>
                                </tr>--%>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

