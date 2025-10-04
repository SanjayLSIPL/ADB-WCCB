<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Retest_SamRec.aspx.cs" Inherits="Labs_Retest_SamRec" Title="List of Sample's Forwarded By Authorized Officers For Re-Test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="center" id="tbl_Main" runat="server" width="100%" style="border: 0px solid #808080">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Sample(s) Forwarded By Authorized Officers For Re-Test</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView ID="gv_Appication" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                AllowPaging="true" Width="100%" EmptyDataText="There are no smple for re_test.."
                                EmptyDataRowStyle-HorizontalAlign="Center" OnPageIndexChanging="gv_Appication_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Sample ID" DataField="SMPL" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                    <asp:BoundField HeaderText="Description" DataField="DESC" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                    <asp:BoundField HeaderText="HS Code" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                    <asp:BoundField HeaderText="Sample Dispatch Mode" DataField="MDTRP" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                    <asp:BoundField HeaderText="Sample Dispatch Date" DataField="CRTON" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Mode" Visible="false" Text='<%#Bind("MDTRP") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lbl_SampleID" Visible="false" Text='<%#Bind("SMPL") %>' runat="server"></asp:Label>
                                            <asp:HiddenField runat="server" ID="hid_ConsignmentID" Value='<%#Bind("CONID") %>' />
                                             <asp:HiddenField runat="server" ID="hdnSDDt" Value='<%#Bind("CRTON")%>' />
                                            <asp:LinkButton ID="hyp_Process" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_Process_Click" Text="Process"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
