<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="GenerateSampleID.aspx.cs" Inherits="AO_GenerateSampleID" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) For Generation Of Sample IDs</legend>
                    <asp:GridView runat="server" ID="grd_GenSampleID" AutoGenerateColumns="False" CssClass="mGrid1"
                        AllowPaging="true" PagerStyle-CssClass="pgr" PagerStyle-HorizontalAlign="Right"
                        OnPageIndexChanging="grd_GenSampleID_PageIndexChanging" OnRowCreated="grd_GenSampleID_RowCreated">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" Text='<%# Bind("CIDD") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="USR">
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="Label4" runat="server" Text='<%# Bind("PRD") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Normal">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" Text='<%# Bind("NSMPL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Radiation">
                                <ItemTemplate>
                                    <asp:Label ID="Labe" Text='<%# Bind("RSMPL") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="CNTR">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ID="hdn_RadSam" Value='<%# Bind("RSMPL") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_NorSam" Value='<%# Bind("NSMPL") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_ConID" Value='<%# Bind("CID") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_ItemC" Value='<%# Bind("ITEM") %>' />
                                    <asp:HiddenField runat="server" ID="hdn_HS" Value='<%# Bind("HS") %>' />
                                    <asp:LinkButton runat="server" OnClick="lnk_Generate_Click" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" ID="lnk_Generate" Text="Generate Sample ID"></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER1" visible="false" style="border: 1px solid #FF3399;
                        height: 15px; background-color: #FFCCFF; width: 95%; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER1"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
