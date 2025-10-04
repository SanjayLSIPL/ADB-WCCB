<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ApplicationTrack.aspx.cs" Inherits="Importer_ApplicationTrack" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table align="left" cellpadding="5" cellspacing="5" width="100%">
        <tr>
            <td style="vertical-align: top; margin: 0; background-color: #ffffff;">
                <fieldset style="margin-top: 0; background-color: #ffffff;" runat="server" id="Fieldset1"
                    class="login">
                    <legend style="margin: 0; padding: 0;">ACTIVE NOC APPLICATIONS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="margin-top: 0; vertical-align: top;">
                                <asp:GridView CssClass="mGrid1" runat="server" ID="grd_Current" AutoGenerateColumns="False"
                                    Width="99%" OnRowDataBound="grd_Current_RowDataBound" EmptyDataText ="No Record found." EmptyDataRowStyle-HorizontalAlign ="Center">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%"/>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText ="ApplicationID">
                                        <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="lnk_ViewApps" Text='<%#Bind("CID") %>' ToolTip="Cleck to view the Aplication Details" OnClick="lnk_ViewApps_Click" ForeColor="#3B5998"  
                                            Font-Size="X-Small" Font-Bold ="true" Font-Underline ="true" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>
                                           </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%"/>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="CHA Name" DataField="CHAComp">
                                           <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                         </asp:BoundField>
                                         <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                                <asp:HiddenField ID="hdnConsId" runat="server" Value='<%#Bind("CID_A") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product Details">
                                            <ItemTemplate>
                                                <asp:GridView ID="gridPrdDtls" OnRowDataBound="gridPrdDtls_RowDataBound" runat="server"
                                                    CssClass="mGrid1" AutoGenerateColumns="false">
                                                    <Columns>
                                                       <%-- <asp:BoundField HeaderText="Importer" DataField="IMP">
                                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="XX-Small" />
                                                        </asp:BoundField>--%>
                                                        <asp:BoundField HeaderText="Product(s)" DataField="PRD">
                                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Scrutiny by AO" DataField="STTS">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        </asp:BoundField>
                                                        
                                                        <asp:BoundField HeaderText="Container To be Grounded" DataField="CTG">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        </asp:BoundField>
                                                        
                                                        <asp:BoundField HeaderText="Payment" DataField="PMTST">
                                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="8%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Appointments Given" DataField="INSPOFF">
                                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="20%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Lab Submission" DataField="LAB">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="RES" HeaderText="Analysis Result" Visible="false">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lbl_Payment" Text="MAKE PAYMENT" Visible="false" Font-Size="X-Small"
                                                                    Font-Names="tahoma" Font-Bold="True"></asp:Label>
                                                                <asp:Label runat="server" ID="lbl_Clarification" Text="GIVE CLARIFICATION" Visible="false"
                                                                    Font-Size="X-Small" Font-Names="tahoma" Font-Bold="True"></asp:Label>
                                                                <asp:Label runat="server" ID="lbl_Action" Text="NO ACTION REQUIRED" Visible="false"
                                                                    Font-Size="X-Small" Font-Names="tahoma" Font-Bold="True"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="70%" />
                                            <ItemStyle HorizontalAlign="Center" Width="70%"/>
                                        </asp:TemplateField>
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
