<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ReTest_TestResult.aspx.cs" Inherits="Labs_ReTest_TestResult" Title="Pending for Re-Test Results." %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" id="tbl_Main" runat="server" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) Pending for Re-Test Results </legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <table width="100%" align="center">
                                <tr>
                                    <td align="center" style="width: 100%">
                                        <asp:GridView ID="gv_Appication" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                            AllowPaging="true" Width="100%" EmptyDataText="There are no records avalaible for re_test result update.."
                                            EmptyDataRowStyle-HorizontalAlign="Center">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Sample ID" DataField="SMPL" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                                <asp:BoundField HeaderText="Description" DataField="DESC" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                                <asp:BoundField HeaderText="HS Code" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                                <asp:BoundField HeaderText="Sample Receipt Date" DataField="SMPLRDT" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Zone">
                                                    <ItemTemplate>
                                                        <asp:Image runat="server" ToolTip="Indicates its been more than 10 Days since this sample is pending"
                                                            ID="AlertRed" Height="16px" Width="16px" ImageUrl="~/Images/Alert.gif" />
                                                        <asp:HiddenField runat="server" ID="hid_Diff" Value='<%#Bind("DIFF")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="hyp_Process" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                                            Font-Bold="True" OnClick="lnk_ResultUpdate_Click" runat="server" Text="Update"></asp:LinkButton>
                                                        <asp:Label ID="lbl_SampleID" runat="server" Visible="false" Text='<%#Bind("SMPL")%>'></asp:Label>
                                                        <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr runat="server" id="R_Indicater" visible="false">
                                    <td align="left">
                                        <asp:Image runat="server" ID="Alert1" Height="10px" Width="10px" ImageUrl="~/Images/Alert.gif" />
                                        *Indicates its been more than 10 Days since this sample is pending.
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
