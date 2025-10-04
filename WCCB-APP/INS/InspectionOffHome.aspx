<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="InspectionOffHome.aspx.cs" Inherits="InspectionOfficer_InspectionOffHome"
    Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <link href="/Css/Gridstyle.css" rel="stylesheet" type="text/css" />
    <table width="100%">
        <tr>
            <td align="center">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
            </td>
        </tr>
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Application(s) - Forwarded By Authorized Officer</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView ID="grd_AppAcknoledgedByAO" runat="server" AutoGenerateColumns="false"
                                AllowPaging="True" EmptyDataText="No application(s) forwarded by authorized officer at this time..!"
                                CssClass="mGrid1" Width="100%" OnRowCreated="grd_AppAcknoledgedByAO_RowCreated"
                                OnPageIndexChanging="grd_AppAcknoledgedByAO_PageIndexChanging" EmptyDataRowStyle-HorizontalAlign="Center">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("C_ID") %>'></asp:Label>
                                            <asp:HiddenField runat="server" ID="hid_HSCode" Value='<%#Bind("HS") %>' />
                                            <asp:HiddenField runat="server" ID="hid_Item" Value='<%#Bind("Item") %>' />
                                            <asp:HiddenField runat="server" ID="hid_CID" Value='<%#Bind("C_ID") %>' />
                                            <asp:HiddenField runat="server" ID="lbl_NoSMPL" Value='<%#Bind("NSMPL") %>' />
                                             <asp:HiddenField runat="server" ID="Hdn_BillOfEntry" Value='<%#Bind("BOE") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblName" Text='<%#Bind("CHACOMP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblHS" Text='<%#Bind("DESC") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField >
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblHS" Text='<%#Bind("HS") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Normal">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblSamples" Text='<%#Bind("NSMPL") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Radiation">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblSamples1" Text='<%#Bind("RSMPL") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblComtainer" Text='<%#Bind("CNTID") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%--<asp:Label runat="server" ID="lblApp" Text='<%#Bind("DATE") %>'></asp:Label>--%>
                                            <asp:Label runat="server" ID="lblApp" Text='<%#Bind("appntDt") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDate" Text='<%#Bind("appntTime") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="lnk_Process" Text="Generate Sample ID" OnClick="lnk_Process_Click"
                                                Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                        <ItemStyle HorizontalAlign="Center" Width="6%" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle HorizontalAlign="Center" />
                                <RowStyle HorizontalAlign="Center" />
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
