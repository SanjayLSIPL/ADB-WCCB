<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AppointmentHistory.ascx.cs"
    Inherits="UserControl_AppointmentHistory" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
    <tr>
        <td>
             <asp:GridView ID="gridAckdAppointment" runat="server" Width="100%" CssClass="mGrid1"
                        AutoGenerateColumns="false" EmptyDataText="No Acknowledged Appointments found"
                        EmptyDataRowStyle-HorizontalAlign="Center" 
                        onrowdatabound="gridAckdAppointment_RowDataBound">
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
                                            
                                            <asp:BoundField HeaderText="Importer" DataField="IMP" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30%" ItemStyle-Font-Size="X-Small"  />
                                            <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30%" ItemStyle-Font-Size="X-Small"  />
                                            <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="X-Small" />
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
        </td>
    </tr>
</table>
