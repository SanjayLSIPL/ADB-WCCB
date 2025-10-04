<%@ Control Language="C#" AutoEventWireup="true" CodeFile="InspAssignCHAackHistory.ascx.cs" Inherits="UserControl_InspAssignCHAackHistory" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table border="0" style="width:100%;">
    <tr>
        <td>
            <asp:GridView Width="100%" EmptyDataText="No Inspection History Found For This Consignment...!!!" runat="server" ID="grdGetInpAssCHA_AckDEtails" AutoGenerateColumns="False"
                CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID">
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center"  />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Appointment Date" DataField="AppointmentDt">
                        <HeaderStyle HorizontalAlign="Center"  />
                        <ItemStyle HorizontalAlign="Center"  />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime">
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                     <%--//  Added by Nandan Rai--%>
                    <asp:BoundField HeaderText="Appointment Given On" DataField="ApmntOn">
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Inspector Name" DataField="Inspector">
                        <HeaderStyle HorizontalAlign="Center"  />
                        <ItemStyle HorizontalAlign="Center"  />
                    </asp:BoundField>

                         <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation">
                        <HeaderStyle HorizontalAlign="Center"  />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>

                           <asp:BoundField HeaderText="Acknowledged By CHA" DataField="IsAcknowledged">
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                         <asp:BoundField HeaderText="Acknowledged On" DataField="ApptOn">
                        <HeaderStyle HorizontalAlign="Center"  />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
             
                    <asp:BoundField HeaderText="AO Remarks" DataField="AORmk">
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>

                     <asp:BoundField HeaderText="User Remarks" DataField="URemak">
                        <HeaderStyle HorizontalAlign="Center"  />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>

</table>