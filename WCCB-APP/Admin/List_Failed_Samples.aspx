<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="List_Failed_Samples.aspx.cs" Inherits="Admin_List_Failed_Samples" Title="Untitled Page" %>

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
                    <legend>FAILED SAMPLE(S)</legend>
                    <asp:GridView ID="GV_FailedSamples" PageSize="10" AllowPaging="True" runat="server"
                        AutoGenerateColumns="false" CssClass="mGrid1" 
                        EmptyDataText="No Record(s) Found..." 
                        onpageindexchanging="GV_FailedSamples_PageIndexChanging">
                        <RowStyle />
                        <AlternatingRowStyle />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="CID" HeaderText="Consignment ID" HeaderStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="SAMID" HeaderText="Sample ID" HeaderStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="BOE" HeaderText="BOE" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="BOED" HeaderText="BOE Date" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="CHA" HeaderText="CHA" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="IMP" HeaderText="Importer" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="LAB" HeaderText="Lab Name" HeaderStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField DataField="Result" HeaderText="Lab Result" HeaderStyle-Width="10%"
                                HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

