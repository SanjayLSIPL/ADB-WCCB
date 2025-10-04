<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="Application_Status.aspx.cs" Inherits="CHA_Application_Status" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <fieldset style="margin-top: 0;" runat="server" id="Fieldset1" class="login">
                    <legend style="margin: 0; padding: 0;">ACTIVE NOC APPLICATIONS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="center" style="margin-top: 0; vertical-align: top;">
                                <asp:GridView CssClass="mGrid1" PageSize="20" runat="server" ID="grd_Current" AutoGenerateColumns="False"
                                    Width="100%" OnRowDataBound="grd_Current_RowDataBound" AllowPaging="true" OnPageIndexChanging="grd_Current_PageIndexChanging">
                                    <%--<Columns>
                                       <asp:TemplateField HeaderText="Sr">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="ApplicationID" DataField="CID">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Importer" DataField="IMP">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Product(s)" DataField="PRD">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Exporting Country">
                                            <ItemTemplate>
                                                <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Scrutiny" DataField="STTS">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Payment" DataField="PMTST">
                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Appointment" DataField="INSPOFF">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Lab Submission" DataField="LAB">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="RES" HeaderText="Analysis Result">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnk_Payment" Text="PAY" Visible="false" Font-Size="X-Small"
                                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_Payment_Click"></asp:LinkButton>
                                                <asp:LinkButton runat="server" ID="lnk_Clarification" Text="Clarify" Visible="false"
                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                    OnClick="lnk_Clarification_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                                        </asp:TemplateField>
                                    </Columns>--%>
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="ApplicationID" DataField="CID">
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
                                                        <asp:TemplateField HeaderText="Action" Visible="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="lnk_Payment" Text="PAY" Visible="false" Font-Size="X-Small"
                                                                    Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" OnClick="lnk_Payment_Click"></asp:LinkButton>
                                                                <asp:LinkButton runat="server" ID="lnk_Clarification" Text="Clarify" Visible="false"
                                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                    OnClick="lnk_Clarification_Click"></asp:LinkButton>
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
                                            </ItemTemplate>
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
