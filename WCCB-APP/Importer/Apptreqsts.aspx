<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Apptreqsts.aspx.cs" Inherits="Importer_Apptreqsts" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <fieldset>
        <legend>Appointment Request(s)</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td colspan="2" style="border-style: none;">
                    <asp:GridView ID="gridAppntmentRequest" runat="server" Width="100%" CssClass="mGrid1"
                        PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr" AutoGenerateColumns="false"
                        EmptyDataText="No Appointment Request(s) found" EmptyDataRowStyle-HorizontalAlign="Center"
                        OnPageIndexChanging="gridAppntmentRequest_PageIndexChanging" 
                        onrowdatabound="gridAppntmentRequest_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consignment ID">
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
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                <ItemStyle HorizontalAlign="Center" Width="13%" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Appointment Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gridAppntDtl" runat="server"  Width="100%" CssClass="mGrid1"
                                        AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>                                           
                                            <asp:TemplateField HeaderText="Appointment Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Font-Size="X-Small" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-Width="15%"
                                                ItemStyle-HorizontalAlign="Center"  ItemStyle-Font-Size="X-Small" />
                                            <asp:BoundField HeaderText="Requested On" DataField="RequestedOn" ItemStyle-Width="10%"
                                                ItemStyle-HorizontalAlign="Center"   ItemStyle-Font-Size="X-Small"/>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Center" Width="50%" />
                                <ItemStyle HorizontalAlign="Center" Width="50%" />
                            </asp:TemplateField>                          
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:LinkButton ID="linkAppntHistory" runat="server" OnClick="linkAppntHistory_Click"
                                        Text="View History" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
                                        ForeColor="#3B5998" Font-Bold="True" CausesValidation="false">
                                    </asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                          <%--  <asp:TemplateField HeaderText="Appointment Date">
                                <ItemTemplate>
                                    <asp:Label ID="lblAppointmntDt" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                          
                            <asp:BoundField HeaderText="Appointment Time" DataField="AppointmentTime" ItemStyle-Width="15%"
                                ItemStyle-HorizontalAlign="Center" />
                            <asp:BoundField HeaderText="Requested On" DataField="RequestedOn" ItemStyle-Width="10%"
                                ItemStyle-HorizontalAlign="Center" />--%>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
