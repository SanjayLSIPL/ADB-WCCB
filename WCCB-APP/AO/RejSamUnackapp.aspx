<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="RejSamUnackapp.aspx.cs" Inherits="AO_RejSamUnackapp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of  Rejected Sample un-Acknowledged Appointments</legend>
                   
                    <asp:GridView CssClass="mGrid1" EmptyDataText="No New Appointment Are Available At This Time In This Bin."
                        PageSize="10" AllowPaging="True" runat="server" ID="gridNotVisitedAppnt" Width="100%"
                        AutoGenerateColumns="False" OnRowDataBound="gridNotVisitedAppnt_RowDataBound"
                        OnPageIndexChanging="gridNotVisitedAppnt_PageIndexChanging">
                        <EmptyDataRowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                       <asp:HiddenField ID="hdnCHK" runat="server" Value='<%#Bind("ConsignmentID")%>' />
                                    <asp:HiddenField ID="hdnCFSLoc" runat="server" Value='<%#Bind("CFSLocation") %>' />
                                    <asp:HiddenField ID="hdndate" runat="server" Value='<%#Bind("AppointmentDateTime") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                <ItemStyle HorizontalAlign="Center" Width="4%" />
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Consignment ID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                                       <asp:TemplateField HeaderText="Product">
                                <ItemTemplate>
                                    <asp:GridView ID="gridProduct" runat="server" Width="100%"  AutoGenerateColumns="False"
                                       >
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProduct" runat="server" Text='<%#Bind("Product") %>'></asp:Label>
                                                  
                                                    
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="20%" Font-Size="X-Small" />
                                                <ItemStyle HorizontalAlign="Center" Width="20%" Font-Size="X-Small" />
                                            </asp:TemplateField>
                                            
                                           
                                            
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                            </asp:TemplateField>
                            
                           
                            <asp:TemplateField HeaderText="CFS Location">
                                <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                  <asp:HiddenField ID="hdnInspOfficerID" runat="server" Value='<%#Bind("InspectionOfficer") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment Date">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Bind("INSDATE") %>'></asp:Label>
                                  
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Inspector">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%#Bind("InspOfficerName") %>'></asp:Label>
                                  
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                        
                        

                      
                            
                        </Columns>
                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                        <EditRowStyle HorizontalAlign="Center" />
                    </asp:GridView>
                </fieldset>
</asp:Content>

