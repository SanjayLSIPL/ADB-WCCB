<%@ Page Title="FOOD IMPORT CLEARANCE SYSTEM" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="AppointmentForApplication.aspx.cs" Inherits="Importer_AppointmentForApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
<table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td style="vertical-align: top; margin: 0;">
                <fieldset style="margin-top: 0;" runat="server" id="Fieldset1" class="login">
                    <legend style="margin: 0; padding: 0;">Appointment for Application(s)</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="margin-top: 0; vertical-align: top;">
                                <asp:GridView CssClass="mGrid1" runat="server" ID="grd_Current" AutoGenerateColumns="False"
                                    Width="100%" AllowPaging="true" PageSize="10" OnPageIndexChanging="grd_Current_PageIndexChanging">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Consignment ID" DataField="CID_A">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <%--<asp:BoundField HeaderText="Importer" DataField="IMP">
                                            <HeaderStyle HorizontalAlign="Center" Width="14%" />
                                            <ItemStyle HorizontalAlign="Center" Width="14%" />
                                        </asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                            <ItemStyle HorizontalAlign="Center" Width="6%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Product(s)" DataField="Prd">
                                            <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                            <ItemStyle HorizontalAlign="Center" Width="25%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Appointment" DataField="INSPOFF">
                                            <HeaderStyle HorizontalAlign="Center" Width="26%" />
                                            <ItemStyle HorizontalAlign="Center" Width="26%" />
                                        </asp:BoundField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" CssClass="pgr" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>

