<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="MyHome.aspx.cs" Inherits="AO_MyHome" Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">

    <script language="JavaScript" type="text/javascript">

        function SearchValidate() {
            var txtSearch = document.getElementById('ctl00_ContentMainINSIDE_txt_Search');
            if (txtSearch.value == "") {

                alert("Please enter relevant field for the search.");
                return false;
            }
            else {
                return true;
            }
        }

    </script>

    <asp:ScriptManager ID="SM" runat="server">
    </asp:ScriptManager>
    <%--<asp:UpdatePanel ID="Upnl" runat="server">
        <ContentTemplate>
            <asp:Timer runat="server" ID="Timer" Interval="120000" OnTick="Timer_Tick">
            </asp:Timer>--%>
    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
        <tr>
            <td style="width: 50%" align="left">&nbsp;&nbsp; &nbsp;<asp:HyperLink ID="HylChangePass" Text="Change Password" Font-Names="tahoma"
                ForeColor="#3B5998" Font-Size="Small" Font-Underline="true" ToolTip="Click here to change the password." Font-Bold="true"
                NavigateUrl="~/AO/ChangePassword.aspx" runat="server"></asp:HyperLink>
                &nbsp;&nbsp;
                     <span style="font: bold;"><b>|</b></span>
                &nbsp;<asp:HyperLink ID="HyperLink1" Text="Create Draft Application" Visible="false" Font-Names="tahoma"
                    ForeColor="#3B5998" Font-Size="Small" Font-Underline="true" ToolTip="Click here to change the password." Font-Bold="true"
                    NavigateUrl="~/AO/TempConsignment_Details.aspx" runat="server"></asp:HyperLink>

                <%--Added By Nandan Rai date(19/02/2016)--%>

                <br />
                <br />
                &nbsp;&nbsp; &nbsp;<asp:HyperLink ID="HyperLink2" Text="PENDING APPLICATION(S) DASHBOARD" Font-Names="tahoma"
                    ForeColor="#3B5998" Font-Size="Small" Font-Underline="true" ToolTip="PENDING DASHBOARD APPLICATION(S)" Font-Bold="true"
                    NavigateUrl="~/AO/PENDINGAPP_DASHBOARD.aspx" runat="server"></asp:HyperLink>
            </td>
            <td align="right" style="border: 1px solid #C0C0C0; width: 50%">
                <table>
                    <tr>
                        <td style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold">Search By :&nbsp;
                        </td>
                        <td style="vertical-align: middle;">
                            <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="drp_Search" Font-Bold="True"
                                Font-Names="Trebuchet MS" Font-Size="Smaller">
                                <asp:ListItem Text="Bill Of Entry" Value="BOE"></asp:ListItem>
                                <asp:ListItem Selected="True" Text="Consignment ID" Value="CID"></asp:ListItem>
                                <asp:ListItem Text="Custom House Agent" Value="CHA"></asp:ListItem>
                                <asp:ListItem Text="Importer IE Code" Value="IEC"></asp:ListItem>
                                <asp:ListItem Text="Importer Name" Value="IMP"></asp:ListItem>
                                <asp:ListItem Text="NOC Number" Value="NOC"></asp:ListItem>
                                <asp:ListItem Text="Product Name" Value="PRD"></asp:ListItem>
                                <asp:ListItem Text="Product HS Code" Value="HSC"></asp:ListItem>
                                <asp:ListItem Text="Sample ID" Value="SMP"></asp:ListItem>
                                <asp:ListItem Text="Source Country" Value="SRC"></asp:ListItem>
                                <asp:ListItem Text="Container ID" Value="CONID"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:TextBox runat="server" ID="txt_Search" CssClass="textEntry1"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btn_Search" Width="60px" Text="Find" CssClass="button"
                                OnClick="btn_Search_Click" OnClientClick="return SearchValidate();" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>


            <td style="width: 50%; vertical-align: top;" runat="server" visible="false">
                <fieldset style="margin: 0; height: 182px" runat="server" id="Fieldset5" class="login">
                    <legend>CHA Registration(s)</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="left" style="border-style: solid solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">New CHA Registration
                                    Application(s) : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_CHA_Regstrtn" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_CHA_Regstrtn_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Approved/Rejected
                                    CHA Registration Application(s) : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Apprvd_Regtrtn" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Apprvd_Regtrtn_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr visible="false" id="TR_Rejcted" runat="server">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Rejected CHA Registration
                                    Application(s) : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Rejctd_Regtrtn" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Rejctd_Regtrtn_Click"></asp:LinkButton>
                            </td>
                        </tr>

                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Pending CHA Profile Update Request(s) : </span>&nbsp;
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_CHALicRenewal" ToolTip="Click To View"
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_CHALicRenewal_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr visible="false" id="TR_CSF" runat="server">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; visibility: hidden; font-weight: bold; font-size: x-small;">CFS Location Account(s) : </span>&nbsp;
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_CFS_Lctn" Visible="false" ToolTip="Click To View"
                                    Font-Bold="True" Text="00" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_CFS_Lctn_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>

            <td style="width: 50%; vertical-align: top;" runat="server" visible="false">
                <fieldset style="margin: 0;" runat="server" id="Fieldset2">
                    <legend>Appointment(s)</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="left" style="border-style: solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Total No. of Pending
                                    Appointment(s) : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Waiting_Appoint" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Waiting_Appoint_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Appointment(s)
                                    Waiting for User Acknowledgement : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Wtng_UsrAck" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Wtng_UsrAck_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Rejected Sample Appointment(s)
                                    Waiting for User Acknowledgement : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnkRejsample" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnkRejsample_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Appointment Change
                                    Request(s) by Applicants : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_CR_Applicant" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_CR_Applicant_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Rejected Sample Appointment Change
                                    Request(s) by Applicants : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lblRejsAppr" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lblRejsAppr_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Appointment Change
                                    Request(s) by Inspectors : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_CR_INS" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_CR_INS_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Rejected Sample Appointment Change
                                    Request(s) by Inspectors : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnkRejsApIns" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnkRejsApIns_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    for which discrepancies Reported by Inspectors : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_discrepancies_INS" ToolTip="Click To View"
                                    Font-Bold="True" Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_discrepancies_INS_Click"></asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                </fieldset>
            </td>
        </tr>
        <tr>
            <td style="width: 50%; vertical-align: top;">
                <fieldset style="margin: 0; height: 360px" runat="server" id="Fieldset4" class="login">
                    <legend>Scrutiny/NOC</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    for Discrepancy Verification : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Descrepancy_Vrfctn" ToolTip="Click To View"
                                    Font-Bold="True" Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_Descrepancy_Vrfctn_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    for Which Discrepancies were Fixed by Applicants : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Descrepancy_FxdByApplcnt" ToolTip="Click To View"
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_Descrepancy_FxdByApplcnt_Click"></asp:LinkButton>
                            </td>
                        </tr>

                        <tr>
                            <td align="left" style="border-style: solid solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications under scrutiny : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnkAppScrunity" ToolTip="Click To View" Text=""
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnkAppScrunity_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr >
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications under Importer Clarification : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Sent_Clarification" ToolTip="Click To View"
                                    Text="" Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_Sent_Clarification_Click"></asp:LinkButton>
                            </td>
                        </tr>
                         <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications Clarified by Importer : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Clarified" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Clarified_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr >
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications rejected in scrutiny : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Rjctd_scrtny" ToolTip="Click To View" Text=""
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_Rjctd_scrtny_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications under inspection : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_new_Inspection" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false" OnClick="lnk_new_Inspection_Click"></asp:LinkButton>
                            </td>
                        </tr>
                         <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications issued NOC: </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Issuance_NOC" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Issuance_NOC_Click"></asp:LinkButton>
                            </td>
                        </tr>

                        <tr>
                            <td align="left" style="border-style: solid solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Applications NOC rejected : </span>
                            </td>
                             <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_RR_Insp" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_RR_Insp_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    Assigned Inspector for NOC : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_AssignTO_NOC" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false" OnClick="lnk_IAssignTO_NOC_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Sample(s) Recommended for NOC by TO : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Recomm_NOC" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false" OnClick="lnk_Recomm_NOC_Click"></asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                </fieldset>
            </td>
            <td style="width: 50%; vertical-align: top;" runat="server" visible="false">
                <fieldset style="margin: 0;" runat="server" id="Fieldset3">
                    <legend>Sampling & Sample Submission to Lab</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="left" style="border-style: solid solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Samples(s) to be
                                    Forwarded to Lab : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Wtng_FrwdLab" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Wtng_FrwdLab_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Samples(s) Forwarded
                                    to Lab : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Frwrdd_ToLab" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Frwrdd_ToLab_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Samples(s) Acknowledged
                                    by Lab : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Ack_ByLab" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Ack_ByLab_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Samples(s) not
                                    Fit For Analysis : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_NotFit_Anlysis" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_NotFit_Anlysis_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s) Waiting for Sampling : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="linkappsampling" ToolTip="click to view" Font-Bold="true"
                                    Text="" Font-Names="tahoma" ForeColor="#3b5998" Font-Size="x-large" Font-Underline="false"
                                    OnClick="linkappsampling_click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
            
        </tr>
        <tr>
            <td id="Td1" style="width: 50%; vertical-align: top;" runat="server" visible="false">
                <fieldset style="margin: 0; height: 326px" runat="server" id="Fieldset1">
                    <legend>Scrutiny</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0px;">
                         
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: solid solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Total New NOC Application(s)
                                    : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_New" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_New_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        
                       
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    waiting for Payment : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Payment_Done" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Payment_Done_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        
                        
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    Assiged to TO : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnkRecall" ToolTip="Click To View" Text=""
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnkRecall_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Application(s)
                                    Assiged to TO [Log Details] : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnkLog" ToolTip="Click To View" Text=""
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnkLog_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">&nbsp;Application(s) Pending For Scrutiny Check:</span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_TOPendingApp" ToolTip="Click To View" Text=""
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_TOPendingApp_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: red; font-weight: bold; font-size: x-small;">&nbsp;Application(s) Pending For BOE Detail(s) Scrutiny: </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnkBOEDtl" ToolTip="Click To View" Text=""
                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnkBOEDtl_Click"></asp:LinkButton>
                            </td>
                        </tr>

                    </table>
                </fieldset>
            </td>
            <td style="width: 50%; vertical-align: top;" runat="server" visible="false">
                <fieldset style="margin: 0;" runat="server" id="Fieldset6" class="login">
                    <legend>Re-Testing</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="left" style="border-style: solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Number of Re-test
                                    Request(s) Received : </span>
                            </td>
                            <td align="center" style="border-style: solid solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Rtst_Rqst" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Rtst_Rqst_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Re-test Application(s)
                                    for which Payment is done : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Rtst_Pymnt" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_Rtst_Pymnt_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Forward Re-test
                                    Sample(s) to Lab : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_FrwrdSmpl_Lab" ToolTip="Click To View" Font-Bold="True"
                                    Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="false"
                                    OnClick="lnk_FrwrdSmpl_Lab_Click"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="border-style: none solid solid solid; width: 85%; border-width: 1px; border-color: #CCCCCC; padding-left: 5px;">
                                <span style="color: #404040; font-weight: bold; font-size: x-small;">Re-test Application(s)
                                    for Issuance of NOC : </span>
                            </td>
                            <td align="center" style="border-style: none solid solid none; width: 15%; border-width: 1px; border-color: #CCCCCC">
                                <asp:LinkButton runat="server" ID="lnk_Rtst_Issuance_NOC" ToolTip="Click To View"
                                    Font-Bold="True" Text="" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                    Font-Underline="false" OnClick="lnk_Rtst_Issuance_NOC_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
    <%--</ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Timer" EventName="Tick" />
        </Triggers>
    </asp:UpdatePanel>--%>
</asp:Content>
