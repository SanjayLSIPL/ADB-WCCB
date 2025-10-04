<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AppntHistory.ascx.cs"
    Inherits="UserControl_AppntHistory" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%">
    <tr>
        <td>
            <asp:GridView ID="gridAppntment" runat="server" Width="100%" CssClass="mGrid1"
                AutoGenerateColumns="false" EmptyDataText="No Acknowledged Appointments found"
                EmptyDataRowStyle-HorizontalAlign="Center" 
                onrowdatabound="gridAppntment_RowDataBound" >
                <Columns>
                    <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Consignment ID" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-Width="12%">
                        <ItemTemplate>
                            <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CFS Location"  ItemStyle-Width="15%" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblCFS" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                    </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Appointment Details"  ItemStyle-Width="79%">
                    <ItemTemplate>
                    <asp:GridView ID="gridAppointmntDtls" runat="server" Width="100%" CssClass="mGrid1"
                                        AutoGenerateColumns="false" 
                                        EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>                                   
                                         
                                            <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" ItemStyle-Width="15%" />
                                            <asp:BoundField HeaderText="Appointment Time"  ItemStyle-Width="15%" DataField="AppointmentTime" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                                 <asp:BoundField HeaderText="Initiated By"  ItemStyle-Width="10%" DataField="InitiatedBy" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                                  <asp:BoundField HeaderText="Inspector"  ItemStyle-Width="15%" DataField="Inspector" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                                  <asp:BoundField HeaderText="AO Remark"  ItemStyle-Width="25%" DataField="AORmk" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                                 <asp:BoundField HeaderText="User Remark"  ItemStyle-Width="25%" DataField="UsrRmk" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                                  <asp:BoundField HeaderText="Status"  ItemStyle-Width="10%" DataField="STT" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-Font-Size="X-Small" />
                                        </Columns>
                                    </asp:GridView>
                    </ItemTemplate>
                    </asp:TemplateField>
                   <%-- <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt" />
                    <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" />
                    <asp:BoundField HeaderText="Initiated By" DataField="InitiatedBy" />
                    <asp:BoundField HeaderText="Inspector" DataField="Inspector" />
                    <asp:BoundField HeaderText="AO Remark" DataField="AORmk" />
                    <asp:BoundField HeaderText="User Remark" DataField="UsrRmk" />
                    <asp:BoundField HeaderText="Status" DataField="STT" />--%>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
