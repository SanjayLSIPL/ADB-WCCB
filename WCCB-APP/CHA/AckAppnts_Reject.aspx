<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="AckAppnts_Reject.aspx.cs" Inherits="CHA_AckAppnts_Reject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <fieldset>
        <legend>Acknowledge Appointments for samples Rejected by TO/Lab</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                
                <td style="margin-left: 5px;" align="left">
                    <asp:ScriptManager ID="scriptMngr1" runat="server">
                    </asp:ScriptManager>
                    <asp:GridView ID="gridAcknowledgeAppointmnt" runat="server" Width="100%" CssClass="mGrid1"
                        AutoGenerateColumns="false" EmptyDataText="No Acknowledge Appointments found"
                        PageSize="10" AllowPaging="true" PagerStyle-CssClass="pgr" EmptyDataRowStyle-HorizontalAlign="Center"
                        OnRowDataBound="gridAcknowledgeAppointmnt_RowDataBound" OnPageIndexChanging="gridAcknowledgeAppointmnt_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="4%">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" />--%>
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Exporting Country">
                                <ItemTemplate>
                                    <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Importer">
                                <ItemTemplate>
                                    <asp:GridView ID="gridImp" runat="server" AutoGenerateColumns="false" Width="100%"  EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Company Name" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpName" runat="server" Text='<%#Bind("ComapnyName") %>'></asp:Label>
                                                   
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="IECODE" DataField="IECODE" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small" />
                                           
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                   <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                <ItemStyle HorizontalAlign="Center" Width="25%" />
                            </asp:TemplateField>
                          <%--  <asp:BoundField HeaderText="Importer" DataField="ComapnyName" />--%>
                            <asp:TemplateField HeaderText="Product Details">
                                <ItemTemplate>
                                    <asp:GridView ID="gvPrd" runat="server" AutoGenerateColumns="false" Width="100%" EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:BoundField HeaderText="PRODUCT" DataField="Prd" ItemStyle-Width="50%" HeaderStyle-Width="50%" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField HeaderText="HSCODE" DataField="HS" ItemStyle-Width="10%" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />
                                         <%--   <asp:BoundField HeaderText="CFS Location" DataField="CFSLocation" ItemStyle-Width="10%" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center" />--%>
                                       <%--  <asp:TemplateField HeaderText="Appointment Date" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small" ItemStyle-Width="30%" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpName" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                               </ItemTemplate>
                                            </asp:TemplateField>--%>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="55%" />
                                <ItemStyle HorizontalAlign="Center" Width="55%" />
                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="Appointment Date" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small" ItemStyle-Width="30%" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblImpName" runat="server" Text='<%#Bind("AppointmentDt") %>'></asp:Label>
                                               </ItemTemplate>
                                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                      <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                      <asp:HiddenField ID="hdnCFS" runat="server" Value='<%#Bind("CFSLocation") %>' />
                                     <asp:HiddenField ID="hdnApptDt" runat="server" Value='<%#Bind("ApptDate") %>' />
                                     <asp:HiddenField ID="hdnInsp" runat="server" Value='<%#Bind("Inspector") %>' />
                                   
                                <asp:LinkButton ID="lnkProcess" runat="server" Text="Process" CommandName="Process" Font-Size="X-Small"
                                        Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnkProcess_Click"></asp:LinkButton>
                              </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Left" Width="17%" />
                                <ItemStyle HorizontalAlign="Left" Width="17%" />
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
    
</asp:Content>

