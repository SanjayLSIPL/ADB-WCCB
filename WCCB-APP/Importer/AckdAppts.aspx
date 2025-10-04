<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="AckdAppts.aspx.cs" Inherits="Importer_AckdAppts" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset>
        <legend>Acknowledged Appointments</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td colspan="2" style="border-style: none;">
                    <%--<asp:GridView ID="gridAckdAppointment" runat="server" Width="100%" CssClass="mGrid1"
                        PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr" AutoGenerateColumns="false"
                        EmptyDataText="No Acknowledged Appointments found" EmptyDataRowStyle-HorizontalAlign="Center"
                        OnRowDataBound="gridAckdAppointment_RowDataBound" 
                        onpageindexchanging="gridAckdAppointment_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="15%">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridAppointmntDtls" runat="server" Width="100%" CssClass="mGrid1"
                                        AutoGenerateColumns="false" EmptyDataText="No Acknowledged Appointments found"
                                        EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:BoundField HeaderText="Importer" DataField="IMP" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Width="30%" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Width="30%" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>--%>
                    <asp:GridView ID="gridAckdAppointment" runat="server" Width="100%" CssClass="mGrid1"
                        PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr" AutoGenerateColumns="false"
                        EmptyDataText="No Acknowledged Appointments found" EmptyDataRowStyle-HorizontalAlign="Center"
                        OnRowDataBound="gridAckdAppointment_RowDataBound" OnPageIndexChanging="gridAckdAppointment_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridAppointmntDtls" runat="server" Width="100%" CssClass="mGrid1"
                                        AutoGenerateColumns="false" EmptyDataText="No Acknowledged Appointments found"
                                        EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                           <%-- <asp:BoundField HeaderText="Importer" DataField="IMP" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Width="30%" ItemStyle-Font-Size="X-Small" />--%>
                                            <%--<asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30%" ItemStyle-Font-Size="X-Small"  />--%>
                                            <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                <ItemStyle HorizontalAlign="Center" Width="40%" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:LinkButton ID="linkAppntHistory" runat="server" OnClick="linkAppntHistory_Click"
                                        Text="View Appointment History" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" CausesValidation="false">
                                    </asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
