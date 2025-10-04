<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="RejNotFitAnalysisApp.aspx.cs" Inherits="INS_RejNotFitAnalysisApp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <br />
     <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <table align="center" width="100%" style="border: 0px solid #808080">
        
        <tr>
            <td align="left">
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Rejected Sample Application(s) - For Visual Inspection</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            
                            <asp:GridView ID="gvSampleUpdate" runat="server" AutoGenerateColumns="false" AllowPaging="True"
                                EmptyDataText="No application for update visual inspection at this time..." CssClass="mGrid1"
                                Width="100%" PageSize="12" PagerSettings-Mode="Numeric" OnRowDataBound="gvSampleUpdate_RowDataBound"
                                >
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consignment ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#Bind("C_ID") %>'></asp:Label>
                                           <asp:HiddenField runat="server" ID="hdnAppID" Value='<%#Bind("C_ID") %>' />
                                            <asp:HiddenField runat="server" ID="hdnSender" Value='<%#Bind("UC") %>' />
                                            <asp:HiddenField runat="server" ID="hdnAppDate" Value='<%#Bind("AppointmentDateTime") %>' />
                                             <asp:HiddenField runat="server" ID="hdnnewdate" Value='<%#Bind("date") %>' />
                                            <asp:HiddenField runat="server" ID="hdnSample" Value='<%#Bind("sampleid") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CFS Location">
                                    <ItemTemplate>
                                    <asp:Label ID="lblCFSLoc" runat="server" Text='<%#Bind("CFSLocation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Applicant">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblName" Text='<%#Bind("CHACOMP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Inspection Date">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblINS" Text='<%#Bind("INSDATE") %>'></asp:Label>
                                            <asp:HiddenField runat="server" ID="hdndate" Value='<%#Bind("AppointmentDateTime") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Details">
                                        <ItemTemplate>
                                            <asp:GridView ID="gvSampleUpdateDetails" runat="server" AutoGenerateColumns="false"
                                                AllowPaging="false" EmptyDataText="No Application(s) Found..." CssClass="mGrid2"
                                                Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSampleid" Text='<%#Bind("SAMID") %>'></asp:Label>
                                                            <asp:HiddenField runat="server" ID="hdnItemCode" Value='<%#Bind("ItemCode") %>' />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblProduct" Text='<%#Bind("PRDCTS") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="30%" />
                                                    </asp:TemplateField>
                                                   
                                                    
                                                    <asp:TemplateField HeaderText="BOE">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="Label6" Text='<%#Bind("BOE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="AO_Remark">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="Label7" Text='<%#Bind("RemarkByAO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                    </asp:TemplateField>

                                                   
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="45%" />
                                        <ItemStyle HorizontalAlign="Center" Width="45%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl" runat="server" Visible="false" Text="Some product(s) are pending."></asp:Label>
                                            <asp:LinkButton ID="lnk_View" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                                Font-Bold="true" ForeColor="#3B5998" Text="Print Sample ID" OnClick="lnk_View_Click" ></asp:LinkButton><br />
                                          <asp:Label ID="lblm" runat="server" Visible="false" Text="Or"></asp:Label>  <br />
                                            <asp:LinkButton runat="server" ID="lnkProcess" Text="Update Inspection" Font-Size="X-Small"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="true" OnClick="lnkProcess_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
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

