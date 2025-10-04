<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="LimitAssApplication.aspx.cs" Inherits="AO_LimitAssApplication" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <fieldset>
        <legend>Clarification for  Re-assignment</legend>
        <table id="Table4" runat="server" cellpadding="5" cellspacing="0" width="100%" border="0">
            <tr>
                <td colspan="2" style="border-style: none;">
                    <asp:GridView ID="GvVinotdone" runat="server" Width="100%" CssClass="mGrid1"
                       PagerStyle-CssClass="pgr" AutoGenerateColumns="false"
                        EmptyDataText="No Application(s) found" EmptyDataRowStyle-HorizontalAlign="Center"
                       >
                        <Columns>
                           
                            <asp:TemplateField HeaderText="Consignment ID" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-Width="15%">
                                <ItemTemplate>
                                    <asp:Label ID="lblConsignId" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                <ItemStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cfs Location">
                                <ItemTemplate>
                                    
                                     <asp:Label ID="CfsLoc" runat="server" Text='<%#Bind("CfsLoc") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                <ItemStyle HorizontalAlign="Center" Width="7%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Inspector Remark">
                                <ItemTemplate>
                                    <asp:Label ID="Remark" runat="server" Text='<%#Bind("InsRemark") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>

                             

                            <asp:TemplateField HeaderText="Inspector">
                                <ItemTemplate>
                                    <asp:Label ID="InspOfficerName" runat="server" Text='<%#Bind("InspOfficerName") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>


                             <asp:TemplateField HeaderText="AO Remark">
                                <ItemTemplate>
                                    <asp:Label ID="AO_Remark" runat="server" Text='<%#Bind("AORemark") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CHA/Importer Remark">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%#Bind("CHARemark") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Inspection Date">
                                <ItemTemplate>
                                    <asp:Label ID="InspectionDate" runat="server" Text='<%#Bind("InspectionDate") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sent for Clarification On">
                                <ItemTemplate>
                                    <asp:Label ID="Label3" runat="server" Text='<%#Bind("CreatedOn") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Clarified On">
                                <ItemTemplate>
                                    <asp:Label ID="UpdatedOn" runat="server" Text='<%#Bind("UpdatedOn") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnFlag" runat="server" Value='<%#Bind("ApprovalReq") %>' />
                                    <asp:LinkButton ID="linkProcess" runat="server" OnClick="ProcessClick"
                                        Text="Process" Font-Underline="true" Font-Size="X-Small" Font-Names="tahoma"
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

