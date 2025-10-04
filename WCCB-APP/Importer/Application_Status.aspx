<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Application_Status.aspx.cs" Inherits="Importer_Application_Status"
    Title="WCCB IMPORT CLEARANCE SYSTEM" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <fieldset style="margin-top: 0; background-color: #ffffff;" runat="server" id="Fieldset1"
                    class="login">
                    <legend style="margin: 0; padding: 0;">ACTIVE NOC APPLICATIONS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="margin-top: 0; vertical-align: top;">
                                <asp:GridView CssClass="mGrid1" runat="server" ID="grd_Current" AutoGenerateColumns="False"
                                    Width="99%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ApplicationID">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnk_ViewApps" Text='<%#Bind("CID") %>' ToolTip="Cleck to view the Aplication Details"
                                                    OnClick="lnk_ViewApps_Click" ForeColor="#3B5998" Font-Size="X-Small" Font-Bold="true"
                                                    Font-Underline="true" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>
                                            </ItemTemplate>
                                             <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                               <asp:HiddenField ID="hdnConsId" runat="server" Value='<%#Bind("CID_A") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Actions">
                                       <ItemTemplate>
                                         <asp:LinkButton ID="lnkViewDetails" runat="server" Text=" View Details" OnClick="lnkViewDetails_Click"
                                             Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Width="100px" />
                                       </ItemTemplate>
                                         <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                         <ItemStyle HorizontalAlign="Center" />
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
     <table width="100%">
                <tr>
                    <td>
                        <div>
                            <asp:UpdatePanel ID="updtPnlModal" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="PanelModal" Height="500px" Width="1000px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                        <div style="text-align: right; width: 1000px;">
                                            <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                            <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                                ToolTip="Click here to close" OnClick="imgBtnClose_Click" CausesValidation="false" />
                                        </div>
                                        <table width="100%" cellpadding="0" cellspacing="0" id="trApp" runat="server">
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                           <td>
                                        <asp:GridView ID="gridPrdDtls" OnRowDataBound="gridPrdDtls_RowDataBound" runat="server"
                                         CssClass="mGrid1" AutoGenerateColumns="false">
                                         <Columns>
                                             <asp:BoundField HeaderText="Importer" DataField="IMP">
                                                 <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="XX-Small" />
                                             </asp:BoundField>
                                             <asp:BoundField HeaderText="Product(s)" DataField="PRD">
                                                 <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="15%" Font-Size="XX-Small" />
                                             </asp:BoundField>
                                             <asp:BoundField HeaderText="Container To be Grounded" DataField="CTG">
                                                 <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="10%" />
                                             </asp:BoundField>
                                             <asp:BoundField HeaderText="Scrutiny by AO/TO" DataField="STTS">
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
                                                      <asp:BoundField HeaderText="BoE Scrutiny Status (PADS)" DataField="BSTTS">
                                                 <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="10%" />
                                             </asp:BoundField>
                                             <asp:TemplateField HeaderText="Action">
                                                 <ItemTemplate>
                                                         <asp:LinkButton runat="server" ID="lnk_Payment" Text="PAY" Visible="false" Font-Size="X-Small"
                                                         Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_Payment_Click"></asp:LinkButton>
                 
                                                     <asp:Label runat="server" ID="lbl_Clarification" Text="GIVE CLARIFICATION" Visible="false"
                                                         Font-Size="X-Small" Font-Names="tahoma" Font-Bold="True"></asp:Label>
                                                     <asp:Label runat="server" ID="lbl_Action" Text="NO ACTION REQUIRED" Visible="false"
                                                         Font-Size="X-Small" Font-Names="tahoma" Font-Bold="True"></asp:Label>
                                                      <asp:HiddenField ID="hdnAppStatus" runat="server" Value='<%#Bind("SrcClrReqByTO") %>' />
                                                               <%--********************Added By Jitendr as on 26.02.2016**************************** --%>                                                               
                                                      <asp:HiddenField ID="hdnFRCM" runat="server" Value='<%#Bind("FRCM") %>' />
                                                      <asp:Label runat="server" ID="lbl_NOC" Text="AT NOC/NCC GENERATION STAGE" Visible="false" Font-Size="X-Small"
                                                         Font-Names="tahoma" Font-Bold="True"></asp:Label>
                                                <%--********************END**************************** --%>
                                             <%--****************  Added by jitendra as on 20.05.2016********************--%>
                                                        <asp:HiddenField ID="hdnPADR" runat="server" Value='<%#Bind("PADR") %>' />
                                                 <%--*************************END********************************************--%>
                                                 </ItemTemplate>
                                                 <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                 <ItemStyle HorizontalAlign="Center" Width="8%" />
                                             </asp:TemplateField>
                                         </Columns>
                                     </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                            PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                            BackgroundCssClass="modalBackground" Drag="false">
                        </cc1:ModalPopupExtender>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

        </td>
    </tr>
</table>
</asp:Content>
