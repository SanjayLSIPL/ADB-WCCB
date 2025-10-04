<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="List_Rejected_CHA_Reg.aspx.cs" Inherits="Admin_List_Rejected_CHA_Reg" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
<table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="font-weight: bold; vertical-align: middle; text-align: center; border: 1px solid #C0C0C0;
                            width: 15%;">
                            YEAR
                        </td>
                        <td style="font-weight: bold; border-width: 1px; border-style: solid solid solid none;
                            border-color: #C0C0C0; padding-left: 5px; width: 15%;">
                            <asp:DropDownList ID="DDL_Year" runat="server" Width="100%">
                            </asp:DropDownList>
                        </td>
                        <td style="font-weight: bold; text-align: center; vertical-align: middle; border-style: solid solid solid none;
                            border-width: 1px; border-color: #C0C0C0; width: 15%;">
                            MONTH
                        </td>
                        <td style="font-weight: bold; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; width: 15%;">
                            <asp:DropDownList ID="DDL_Month" runat="server" Width="100%">
                            </asp:DropDownList>
                        </td>
                        <td style="text-align: center; vertical-align: middle; border-style: solid solid solid none;
                            border-width: 1px; border-color: #C0C0C0; padding-left: 5px; font-weight: bold;
                            width: 15%;">
                            PORT
                        </td>
                        <td style="font-weight: bold; border-style: solid solid solid none; border-width: 1px;
                            border-color: #C0C0C0; padding-left: 5px; width: 15%;">
                            <asp:DropDownList ID="DDL_Port" runat="server" Width="100%">
                            </asp:DropDownList>
                        </td>
                        <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                            width: 15%;" align="center">
                            <asp:Button runat="server" ID="btn_Search" Text="Search" CssClass="button" Width="70%"
                                OnClick="btn_Search_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>REJECTED CHA REGISTRATION APPLICATION(S)</legend>
                    <asp:GridView runat="server" ID="GV_CHAREG" AutoGenerateColumns="false" AllowPaging="true"
                        PagerStyle-CssClass="pgr" PageSize="15" CssClass="mGrid1" 
                        onpageindexchanging="GV_CHAREG_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="CHA License Number" DataField="CHA_LicenceNo" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Company Name" DataField="ComapnyName" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Location Issued" DataField="IssueLocation" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Issue Date" DataField="DateofIssue" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Valid Till" DataField="ValidUpto" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Port" DataField="Port" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Status" DataField="AOApproval" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Approved By AO" DataField="AO" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-HorizontalAlign="Center" />
                        </Columns>
                        <PagerStyle HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

