<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="ChaHome.aspx.cs" Inherits="CHA_ChaHome" Title="WCCB IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager ID="scriptmanager1" runat="server">
    </asp:ScriptManager>
    <table align="left" cellpadding="0" cellspacing="0" width="100%">
        <tr runat="server" id="trSP">
            <td style="vertical-align: top; margin: 0; background-color: #ffffff; color: red; font-size: 12pt" align="center">Due to hike in Service Tax from 12.36% to 14% and introduction of Swachh Bharat Cess, you have to make extra payment for the samples that were tested post the hike.<br />
                <asp:HyperLink ID="hypSP" runat="server" Text="Click here to make payment" NavigateUrl="~/CHA/ListShortPaymentApp.aspx" Visible="false" ForeColor="#3333cc" CssClass="blink" Font-Bold="true" Font-Size="12pt"></asp:HyperLink><br />
                <span style="font-size: 9pt; color: red">(Please do not pay online if you have made payments already with DD)</span></td>
        </tr>

        <tr>
            <td style="vertical-align: top; background-color: #ffffff;">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>CURRENT STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td style="font-family: Tahoma; width: 50%; font-weight: bold; text-align: left; border: 1px solid #C0C0C0; padding-left: 5px">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of New NOC Application(s) : </span>
                                        </td>
                                        <td align="right" style="border-bottom-style: solid; width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_New" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" OnClientClick="aspnetForm.target ='_self';" Font-Underline="True"
                                                OnClick="lnk_New_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of Application(s) Waiting for Payment : </span>
                                        </td>
                                        <td align="right" style="border-bottom-style: solid; width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Payment" OnClientClick="aspnetForm.target ='_self';" ToolTip="Click To Make Payment" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_Payment_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of Application(s) Waiting for Clarification :&nbsp; </span>
                                        </td>
                                        <td align="right" style="border-bottom-style: solid; width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Clarification" OnClientClick="aspnetForm.target ='_self';" ToolTip="Click To Make Clarification"
                                                Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="True"
                                                Font-Size="X-Large" OnClick="lnk_Clarification_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td align="left" style="width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">Total No. of Appointment(s)
                                                to be Acknowledged:</span>
                                        </td>
                                        <td align="right" style="width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_Stat" OnClientClick="aspnetForm.target ='_self';" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_Stat_Click1"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td align="left" style="width: 75%; border-style: solid solid none none; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">Total No. of Re-Appointment(s)
                                                to be Acknowledged for sample(s) Rejected in Visual Inspection:</span>
                                        </td>
                                        <td align="right" style="width: 25%; border-width: 1px; border-style: solid none none none; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_rejAppts" OnClientClick="aspnetForm.target ='_self';" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" Font-Underline="True" OnClick="lnk_rejAppts_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td align="left" style="width: 75%; border-style: solid solid none none; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: red; font-weight: bold; font-size: smaller;">Total No. of Application(s) For BoE Update (PADS) :</span>
                                        </td>
                                        <td align="right" style="width: 25%; border-width: 1px; border-style: solid none none none; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" OnClientClick="aspnetForm.target ='_self';" ID="lnk_BoEDetails" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Text="" Font-Names="tahoma" Font-Size="X-Large" Font-Underline="True" OnClick="lnk_BoEDetails_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td runat="server" visible="false" style="font-family: Tahoma; width: 50%; text-align: left; border-style: solid solid solid none; border-top-color: #C0C0C0; border-right-color: #C0C0C0; border-bottom-color: #C0C0C0; border-top-width: 1px; border-right-width: 1px; border-bottom-width: 1px;">
                                <table width="100%" cellpadding="0" cellspacing="0" style="background-color: White; height: 176px;">
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of Appointment Change Request(s) Sent :</span>
                                        </td>
                                        <td align="right" style="border-bottom-style: solid; width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" OnClientClick="aspnetForm.target ='_self';" ID="lnk_AckAppnt" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Text="" Font-Underline="True"
                                                OnClick="lnk_AckAppnt_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of Application(s) With Rectifiable Discrepancies</span>
                                        </td>
                                        <td align="right" style="border-bottom-style: solid; width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_VI" OnClientClick="aspnetForm.target ='_self';" ToolTip="Click To Make Payment" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                Text="" OnClick="lnk_VI_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of Application(s) - For Payment (Re-Test Cases) :</span>
                                        </td>
                                        <td align="right" style="border-bottom-style: solid; width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" OnClientClick="aspnetForm.target ='_self';" ID="lnk_PaymntCase" ToolTip="Click To Make Clarification"
                                                Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Underline="True"
                                                Font-Size="X-Large" Text="" OnClick="lnk_PaymntCase_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="width: 75%; border-right-style: solid; border-width: 1px; border-color: #CCCCCC">
                                            <span style="color: #404040; font-weight: bold; font-size: smaller;">&nbsp;Total No.
                                                of Inactive Application(s) :</span>
                                        </td>
                                        <td align="right" style="width: 25%; border-width: 1px; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" OnClientClick="aspnetForm.target ='_self';" ID="lnk_InactiveApp" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Text="" Font-Names="tahoma" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_InactiveApp_Click"></asp:LinkButton>&nbsp;&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="width: 75%; border-style: solid solid none none; border-width: 1px; border-color: #CCCCCC;">
                                            <span style="color: red; font-weight: bold; font-size: smaller;">&nbsp;Total No. Appointment(s)
                                               For BoE Clarification (PADS) :</span>

                                        </td>
                                        <td align="right" style="width: 25%; border-width: 1px; border-style: solid solid none none; border-color: #CCCCCC">
                                            <asp:LinkButton runat="server" ID="lnk_BoEClr" ForeColor="#3B5998" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" Font-Size="X-Large" Font-Underline="True" OnClick="lnk_BoEClr_Click"></asp:LinkButton>
                                            &nbsp;&nbsp;
                                        </td>
                                    </tr>

                                </table>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>

        <tr id="trAlert" runat="server">
            <td style="width: 100%; text-align: center; padding-left: 10px; padding-right: 10px;">
                <marquee behavior="alternate" onmouseover="this.setAttribute('scrollamount', 0, 0);" onmouseout="this.setAttribute('scrollamount',3, 0);">
                
                <asp:LinkButton ID="lnk_Alert" runat="server"
                     ForeColor="Red" Font-Bold="true" visible="false" Font-Size="Small" Font-Underline="false" OnClick="lnk_Alert_Click"></asp:LinkButton></marquee>
            </td>
        </tr>
        <tr>
            <td style="width: 100%;" align="center">
                <asp:LinkButton ID="btnshow" runat="server" Text="Labelling Requirements as per FSSAI Regulation(s) 2011"
                    OnClick="btnshow_Click" ForeColor="Blue" Font-Bold="true" Visible="false" Font-Size="Small" Font-Underline="true"></asp:LinkButton>
                <asp:Panel ID="popUpPanel" Height="450px" Width="400px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                    <div id="lablingRag" style="background-color: Blue; color: White;">
                        <table width="400px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                            <tr>
                                <td align="right" style="width: 80%;">
                                    <table width="400px">
                                        <tr>
                                            <td align="left">1. The Labelling Language should be English as per FSS Regulation 2011.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">2. The name, trade name or description of food contained in the package.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">3. The name of the ingredients used in the product in descending order of their
                                                composition weight or volume as the case may be.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">4. Declaration of "Vegetarian" or "Non-Vegetarian" by affixing symbol of "Vegetarian"
                                                or "Non-Vegetarian".
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">5. The name and complete address of the manufacturer and manufacturing unit.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">6. In case where article of food is imported into India, The name and complete address
                                                of the importer in India.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">7. The net weight or number or measure of volume of contents.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">8. Batch number or Lot number or Code number.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">9. The month and year in which the commodity is manufactured or prepared.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">10. Declaration of "Best Before" date on the package.(It can also be expressed in
                                                terms of number of months before the best before date.)
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">11. The nutritional information or nutritional facts per 100gm or 100ml of per serving
                                                of the product shall be given in the label.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">12. Vegetable fats are not permitted in the chocolate under FSS regulations 2011.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnOk" runat="server" Text="Ok" Width="50px" OnClick="btnOk_Click"
                                                    CssClass="button" />
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                </asp:Panel>
                <cc1:ModalPopupExtender ID="Modalpopupextender1" runat="server" BehaviorID="Modalpopupextender1"
                    TargetControlID="btnshow" PopupControlID="popUpPanel" OkControlID="btnOk" BackgroundCssClass="modalBackground">
                </cc1:ModalPopupExtender>
            </td>
        </tr>
        <%--<tr><td style="width: 100%;" align="center"><b><a href="../pdf/PADS_DETAILS.pdf" target="_blank">Scheme of Pre-Arrival Document Scrutiny (PADS) </a><img alt="" src="../Images/new.gif" /><br />
                                                             <a href="../pdf/PADS_USER_MANUAL.pdf" target="_blank">Download User Manual
                                                                for Pre-Arrival Document Scrutiny (PADS) </a><img alt="" src="../Images/new.gif" /></b> </td></tr>--%>

        <tr>
            <td style="vertical-align: top; margin: 0; background-color: #ffffff;">
                <fieldset style="margin-top: 0; background-color: #ffffff;" runat="server" id="Fieldset1"
                    class="login">
                    <legend style="margin: 0; padding: 0;">ACTIVE NOC APPLICATIONS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0; background-color: White;">
                        <tr>
                            <td align="center" style="margin-top: 0; vertical-align: top;">
                                <asp:GridView CssClass="mGrid1" runat="server" ID="grd_Current" AutoGenerateColumns="False"
                                    Width="99%" OnRowDataBound="grd_Current_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>


                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ApplicationID">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnk_ViewApps" Text='<%#Bind("CID") %>' ToolTip="Click to view the Application Details" OnClick="lnk_ViewApps_Click" ForeColor="#3B5998"
                                                    Font-Size="X-Small" Font-Bold="true" Font-Underline="true" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField HeaderText="ApplicationID" DataField="CID">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>--%>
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
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Product(s)" DataField="PRD">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" Font-Size="XX-Small" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Scrutiny by AO/TO" DataField="STTS">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        </asp:BoundField>

                                                        <asp:BoundField HeaderText="Container To be Grounded" DataField="CTG">
                                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                        </asp:BoundField>

                                                        <%--<asp:BoundField HeaderText="Payment" DataField="PMTST">
                                                            <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="8%" Font-Size="XX-Small" />
                                                        </asp:BoundField>--%>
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
                                                                <asp:Label runat="server" ID="lbl_Payment" Text="MAKE PAYMENT" Visible="false" Font-Size="X-Small"
                                                                    Font-Names="tahoma" Font-Bold="True"></asp:Label>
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
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" CssClass="pgr" />
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" style="background-color: #ffffff;">
                                <asp:LinkButton runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                    Font-Bold="True" ID="LinkButton1" Text="View All" OnClick="LinkButton1_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top; margin-top: 0; background-color: White;">
                <fieldset style="margin-top: 0; background-color: white;" runat="server" id="Fieldset2"
                    class="login">
                    <legend style="margin-top: 0;">RECENT NOC(s)</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="background-color: White;">
                        <tr>
                            <td align="center" style="margin-top: 0; vertical-align: top;">
                                <asp:GridView ID="gvApplication" CssClass="mGrid1" AutoGenerateColumns="False" PageSize="5"
                                    PagerSettings-Mode="Numeric" runat="server" OnRowDataBound="gvApplication_RowDataBound"
                                    EmptyDataText="No Application(s) Found..." Width="100%" PagerStyle-CssClass="pgr"
                                    PagerStyle-HorizontalAlign="Right">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Application ID">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnk_ViewAppsNoc" Text='<%#Bind("AppWithDt") %>' ToolTip="Cleck to view the Aplication Details" OnClick="lnk_ViewApps_Click" ForeColor="#3B5998"
                                                    Font-Size="X-Small" Font-Bold="true" Font-Underline="true" OnClientClick="aspnetForm.target ='_blank';"></asp:LinkButton>

                                                <%--<asp:Label runat="server" ID="lblAppDt" Text='<%#Bind("AppWithDt")%>'></asp:Label>--%>
                                                <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("C_ID")%>' />
                                                <asp:HiddenField ID="hdnConsId" runat="server" Value='<%#Bind("C_ID") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="CHA">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCHA" Text='<%#Bind("CHA")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Details">
                                            <ItemTemplate>
                                                <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="mGrid2"
                                                    AlternatingRowStyle-CssClass="alt" EmptyDataText="No Application(s) Found..."
                                                    OnRowDataBound="gvProducts_RowDataBound">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Importer" DataField="Importer" ItemStyle-Width="15%" />
                                                        <asp:BoundField HeaderText="Bill of Entry" DataField="BOE" ItemStyle-Width="10%" />
                                                        <asp:BoundField HeaderText="Item Desc [HS Code]" DataField="Prd" ItemStyle-Width="15%" />
                                                        <asp:BoundField HeaderText="Inspection Officer" DataField="InsOff" ItemStyle-Width="15%" />
                                                        <asp:TemplateField HeaderText="Sampling">
                                                            <ItemTemplate>
                                                                <asp:GridView ID="gvSample" runat="server" CssClass="mGrid2" AutoGenerateColumns="false">
                                                                    <Columns>
                                                                        <asp:BoundField HeaderText="Sample ID" DataField="SamID" HeaderStyle-Width="50%"
                                                                            ItemStyle-Width="50%" />
                                                                        <asp:BoundField HeaderText="Lab Clearance" DataField="Res" HeaderStyle-Width="50%"
                                                                            Visible="false" ItemStyle-Width="50%" />
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="35%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="35%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lbl_Status" Text="NOC Issued"></asp:Label>
                                                                <asp:LinkButton Width="100px" ID="lnkNOC" runat="server" Text="View NOC" OnClick="lnkNOC_Click"
                                                                    Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"
                                                                    Visible="false" />
                                                                <asp:HiddenField ID="hdnBOE" runat="server" Value='<%#Bind("BOE")%>' />
                                                                <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                                                <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Bind("App_ID")%>' />
                                                                <asp:HiddenField ID="hdnItem1" runat="server" Value='<%#Bind("IT")%>' />
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="78%" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:LinkButton runat="server" Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998"
                                    Font-Bold="True" ID="lnk_ViewAllCurrent" Text="View All" OnClick="lnk_ViewAllCurrent_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
